using DataGate.API.Data;
using DataGate.API.DTOs;
using DataGate.API.Extensions;
using DataGate.API.Models;
using DataGate.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace DataGate.API.Controllers;

[Route("api/retrieval-requests")]
[ApiController]
[Authorize]
public class RetrievalRequestsController : ControllerBase
{
    private readonly DataGateDbContext _dbContext;
    private readonly AuditService _auditService;

    private const string _retrievalRequestNotFoundMessage = "Retrieval request not found or you do not have access to it.";
    private const string _groupNotFoundMessage = "Group not found.";
    private const string _ownGroupRequestNotAllowedMessage = "You cannot create a retrieval request for your own group.";
    private const string _existingRequestMessage = "You already have a pending or approved request for this group.";
    private const string _statusChangeOwnRequestMessage = "Only the target organisation can change this request.";
    private const string _concurrentChangeMessage = "This request was changed by someone else. Reload it and try again.";
    private const string _dataRetrievalNotRequesterMessage = "You can't request the data of a retrieval request of which you aren't the requesting organisation.";

    public RetrievalRequestsController(DataGateDbContext dbContext, AuditService auditService)
    {
        _dbContext = dbContext;
        _auditService = auditService;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var response = await FindVisibleRequest(id);
        if (response == null)
        {
            return Problem(detail: _retrievalRequestNotFoundMessage, statusCode: StatusCodes.Status404NotFound);
        }
        return Ok(response);
    }

    [HttpGet("outgoing")]
    public async Task<IActionResult> GetOutgoing([FromQuery] RetrievalRequestStatus? status = null)
    {
        Guid orgId = User.GetOrganisationId();
        var response = await ProjectToResponse(_dbContext.RetrievalRequests
            .Where(rr => rr.RequestingOrganisationId == orgId && (status == null || rr.Status == status)))
            .OrderByDescending(rr => rr.CreatedAt)
            .ToListAsync();
        return Ok(response);
    }

    [HttpGet("incoming")]
    public async Task<IActionResult> GetIncoming([FromQuery] RetrievalRequestStatus? status = null)
    {
        Guid orgId = User.GetOrganisationId();
        var response = await ProjectToResponse(_dbContext.RetrievalRequests
            .Where(rr => rr.TargetOrganisationId == orgId && (status == null || rr.Status == status)))
            .OrderByDescending(rr => rr.CreatedAt)
            .ToListAsync();
        return Ok(response);
    }

    [HttpGet("{id:guid}/data")]
    public async Task<IActionResult> GetData(Guid id)
    {
        var requestResponse = await FindVisibleRequest(id);
        if(requestResponse == null)
        {
            return Problem(detail: _retrievalRequestNotFoundMessage, statusCode: StatusCodes.Status404NotFound);
        }
        Guid orgId = User.GetOrganisationId();
        if(requestResponse.RequestingOrganisationId != orgId)
        {
            return Problem(detail: _dataRetrievalNotRequesterMessage, statusCode: StatusCodes.Status403Forbidden);
        }
        if(requestResponse.Status != RetrievalRequestStatus.Approved)
        {
            return Problem(detail: $"This request is {requestResponse.Status}, data is only available while it is approved.", statusCode: StatusCodes.Status403Forbidden);
        }
        var subjects = await _dbContext.DataSubjects.Where(ds => (ds.GroupId == requestResponse.GroupId) &&
                                                    (ds.OrganisationId == requestResponse.TargetOrganisationId))
                                                    .OrderBy(ds => ds.FullName)
                                                    .Select(ds => new
                                                    {
                                                        Id = ds.Id,
                                                        FullName = ds.FullName,
                                                        DateOfBirth = ds.DateOfBirth,
                                                        AdditionalInfo = ds.AdditionalInfo
                                                    })
                                                    .ToListAsync();
        var subjectList = subjects.Select(s => new SharedDataSubjectResponse
                                                    { 
                                                     FullName = s.FullName,
                                                     DateOfBirth = s.DateOfBirth,
                                                     AdditionalInfo = s.AdditionalInfo
                                                    }).ToList();
        var idList = subjects.Select(s => s.Id).ToList();
        string json = JsonSerializer.Serialize(idList);
        _auditService.Record(orgId, AuditAction.DataRetrieved, requestResponse.Id, json);
        await _dbContext.SaveChangesAsync();
        RetrievedDataResponse response = new RetrievedDataResponse
        {
            GroupName = requestResponse.GroupName,
            RequestId = requestResponse.Id,
            RetrievedAt = DateTime.UtcNow,
            TargetOrganisationName = requestResponse.TargetOrganisationName,
            Subjects = subjectList

        };
        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateRetrievalRequestRequest request)
    {
        Group? group = await _dbContext.Groups.FirstOrDefaultAsync(g => g.Id == request.GroupId);
        if (group == null)
        {
            return Problem(detail: _groupNotFoundMessage, statusCode: StatusCodes.Status400BadRequest);
        }
        Guid orgId = User.GetOrganisationId();
        if (group.OrganisationId == orgId)
        {
            return Problem(detail: _ownGroupRequestNotAllowedMessage, statusCode: StatusCodes.Status400BadRequest);
        }
        bool hasExistingRequest = await _dbContext.RetrievalRequests.AnyAsync(
            rr => rr.GroupId == request.GroupId &&
            rr.RequestingOrganisationId == orgId &&
            (rr.Status == RetrievalRequestStatus.Pending || rr.Status == RetrievalRequestStatus.Approved));
        if (hasExistingRequest)
        {
            return Problem(detail: _existingRequestMessage, statusCode: StatusCodes.Status409Conflict);
        }

        RetrievalRequest retrievalRequest = new RetrievalRequest
        {
            RequestingOrganisationId = orgId,
            TargetOrganisationId = group.OrganisationId,
            GroupId = request.GroupId,
            Comment = request.Comment,
        };
        _dbContext.RetrievalRequests.Add(retrievalRequest);
        _auditService.Record(orgId, AuditAction.RequestCreated, retrievalRequest.Id);
        await _dbContext.SaveChangesAsync();
        RetrievalRequestResponse response = (await FindVisibleRequest(retrievalRequest.Id))!;
        return CreatedAtAction(nameof(GetById), new { id = retrievalRequest.Id }, response);
    }

    [HttpPost("{id:guid}/approve")]
    public async Task<IActionResult> ApproveRequest(Guid id)
    {
        return await ProcessStatusChange(id, RetrievalRequestStatus.Pending, RetrievalRequestStatus.Approved);
    }

    [HttpPost("{id:guid}/reject")]
    public async Task<IActionResult> RejectRequest(Guid id, RejectRevokeRetrievalRequestRequest? request)
    {
        return await ProcessStatusChange(id, RetrievalRequestStatus.Pending, RetrievalRequestStatus.Rejected, request?.DecisionComment ?? "");
    }

    [HttpPost("{id:guid}/revoke")]
    public async Task<IActionResult> RevokeRequest(Guid id, RejectRevokeRetrievalRequestRequest? request)
    {
        return await ProcessStatusChange(id, RetrievalRequestStatus.Approved, RetrievalRequestStatus.Revoked, request?.DecisionComment ?? "");
    }

    private async Task<IActionResult> ProcessStatusChange(Guid id, RetrievalRequestStatus requiredStatus, RetrievalRequestStatus targetStatus, string decisionComment = "")
    {
        Guid orgId = User.GetOrganisationId();
        var request = await _dbContext.RetrievalRequests.FirstOrDefaultAsync(rr => rr.Id == id && 
                                                                            (rr.RequestingOrganisationId == orgId || rr.TargetOrganisationId == orgId));
        if (request == null)
        {
            return Problem(detail: _retrievalRequestNotFoundMessage, statusCode: StatusCodes.Status404NotFound);
        }
        if (request.RequestingOrganisationId == orgId)
        {
            return Problem(detail: _statusChangeOwnRequestMessage, statusCode: StatusCodes.Status403Forbidden);
        }
        if (request.Status != requiredStatus)
        {
            return Problem(detail: $"This request is {request.Status} and cannot become {targetStatus}.", statusCode: StatusCodes.Status409Conflict);
        }
        request.Status = targetStatus;
        if (targetStatus == RetrievalRequestStatus.Rejected || targetStatus == RetrievalRequestStatus.Approved)
        {
            request.DecidedAt = DateTime.UtcNow;
        }
        else if (targetStatus == RetrievalRequestStatus.Revoked)
        {
            request.RevokedAt = DateTime.UtcNow;
        }
        request.DecisionComment = decisionComment;

        AuditAction auditAction = targetStatus switch
        {
            RetrievalRequestStatus.Approved => AuditAction.RequestApproved,
            RetrievalRequestStatus.Rejected => AuditAction.RequestRejected,
            RetrievalRequestStatus.Revoked => AuditAction.RequestRevoked,
            _ => throw new ArgumentOutOfRangeException(nameof(targetStatus))
        };
        _auditService.Record(orgId, auditAction, request.Id, request.DecisionComment);
        try
        {
            await _dbContext.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Problem(detail: _concurrentChangeMessage, statusCode: StatusCodes.Status409Conflict);
        }
        return Ok(await FindVisibleRequest(id));
    }
    
    private async Task<RetrievalRequestResponse?> FindVisibleRequest(Guid id)
    {
        Guid orgId = User.GetOrganisationId();
        var response = await ProjectToResponse(_dbContext.RetrievalRequests
            .Where(rr => rr.Id == id && (rr.RequestingOrganisationId == orgId || rr.TargetOrganisationId == orgId)))
            .FirstOrDefaultAsync();
        return response;
    }

    private IQueryable<RetrievalRequestResponse> ProjectToResponse(IQueryable<RetrievalRequest> query)
    {
        return query.Select(rr => new RetrievalRequestResponse
        {
            Id = rr.Id,
            Comment = rr.Comment,
            Status = rr.Status,
            CreatedAt = rr.CreatedAt,
            RequestingOrganisationId = rr.RequestingOrganisationId,
            RequestingOrganisationName = rr.RequestingOrganisation.Name,
            TargetOrganisationId = rr.TargetOrganisationId,
            TargetOrganisationName = rr.TargetOrganisation.Name,
            GroupId = rr.GroupId,
            GroupName = rr.Group.Name,
            MemberCount = _dbContext.DataSubjects.Count(ds => ds.GroupId == rr.GroupId),
            DecidedAt = rr.DecidedAt,
            DecisionComment = rr.DecisionComment,
            RevokedAt = rr.RevokedAt
        });
    }
}