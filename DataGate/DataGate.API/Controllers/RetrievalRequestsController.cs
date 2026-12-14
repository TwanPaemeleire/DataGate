using DataGate.API.Data;
using DataGate.API.DTOs;
using DataGate.API.Extensions;
using DataGate.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.NetworkInformation;

namespace DataGate.API.Controllers;

[Route("api/retrieval-requests")]
[ApiController]
[Authorize]
public class RetrievalRequestsController : ControllerBase
{
    private readonly DataGateDbContext _dbContext;

    private const string _retrievalRequestNotFoundMessage = "Retrieval request not found or you do not have access to it.";
    private const string _groupNotFoundMessage = "Group not found.";
    private const string _ownGroupRequestNotAllowedMessage = "You cannot create a retrieval request for your own group.";
    private const string _existingRequestMessage = "A retrieval request for this group already exists and is not rejected.";
    private const string _statusChangeOwnRequestMessage = "You cannot approve/reject a request that you sent out.";
    private const string _statusChangeNonPendingRequestMessage = "You cannot approve/reject a request that is not pending.";

    public RetrievalRequestsController(DataGateDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var response = await FindVisibleRequest(id);
        if (response == null)
        {
            return NotFound(_retrievalRequestNotFoundMessage);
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

    [HttpPost]
    public async Task<IActionResult> Create(CreateRetrievalRequestRequest request)
    {
        Group? group = await _dbContext.Groups.FirstOrDefaultAsync(g => g.Id == request.GroupId);
        if (group == null)
        {
            return BadRequest(_groupNotFoundMessage);
        }
        Guid orgId = User.GetOrganisationId();
        if (group.OrganisationId == orgId)
        {
            return BadRequest(_ownGroupRequestNotAllowedMessage);
        }
        bool hasExistingRequest = await _dbContext.RetrievalRequests.AnyAsync(
            rr => rr.GroupId == request.GroupId &&
            rr.RequestingOrganisationId == orgId &&
            (rr.Status == RetrievalRequestStatus.Pending || rr.Status == RetrievalRequestStatus.Approved));
        if (hasExistingRequest)
        {
            return Conflict(_existingRequestMessage);
        }

        RetrievalRequest retrievalRequest = new RetrievalRequest
        {
            RequestingOrganisationId = orgId,
            TargetOrganisationId = group.OrganisationId,
            GroupId = request.GroupId,
            Comment = request.Comment,
        };
        _dbContext.RetrievalRequests.Add(retrievalRequest);
        await _dbContext.SaveChangesAsync();
        RetrievalRequestResponse response = (await FindVisibleRequest(retrievalRequest.Id))!;
        return CreatedAtAction(nameof(GetById), new { id = retrievalRequest.Id }, response);
    }

    [HttpPost("{id:guid}/approve")]
    public async Task<IActionResult> ApproveRequest(Guid id)
    {
        return await ProcessStatusChange(RetrievalRequestStatus.Approved, id);
    }

    [HttpPost("{id:guid}/reject")]
    public async Task<IActionResult> RejectRequest(Guid id)
    {
        return await ProcessStatusChange(RetrievalRequestStatus.Rejected, id);
    }

    private async Task<IActionResult> ProcessStatusChange(RetrievalRequestStatus targetStatus, Guid id)
    {
        Guid orgId = User.GetOrganisationId();
        var request = await _dbContext.RetrievalRequests.FirstOrDefaultAsync(rr => rr.Id == id && 
                                                                            (rr.RequestingOrganisationId == orgId || rr.TargetOrganisationId == orgId));
        if (request == null)
        {
            return NotFound(_retrievalRequestNotFoundMessage);
        }
        if (request.RequestingOrganisationId == orgId)
        {
            return StatusCode(StatusCodes.Status403Forbidden, _statusChangeOwnRequestMessage);
        }
        if (request.Status != RetrievalRequestStatus.Pending)
        {
            return Conflict(_statusChangeNonPendingRequestMessage);
        }
        request.Status = targetStatus;
        request.DecidedAt = DateTime.UtcNow;
        await _dbContext.SaveChangesAsync();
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