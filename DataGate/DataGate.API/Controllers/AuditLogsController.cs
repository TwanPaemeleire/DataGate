using DataGate.API.Data;
using DataGate.API.DTOs;
using DataGate.API.Extensions;
using DataGate.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DataGate.API.Controllers;
[Route("api/audit-logs")]
[ApiController]
[Authorize]
public class AuditLogsController : ControllerBase
{
    private readonly DataGateDbContext _dbContext;
    public AuditLogsController(DataGateDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> GetLogs()
    {
        Guid orgId = User.GetOrganisationId();
        var logs = await _dbContext.AuditLogs.Where(a => a.OrganisationId == orgId || 
                                                   (a.RetrievalRequest != null &&
                                                   (a.RetrievalRequest.RequestingOrganisationId == orgId || 
                                                    a.RetrievalRequest.TargetOrganisationId == orgId)))
                                         .OrderByDescending(a => a.CreatedAt)
                                         .Select(a => new AuditLogResponse
                                         {
                                             Id = a.Id,
                                             Action = a.Action,
                                             CreatedAt = a.CreatedAt,
                                             ActorOrganisationId = a.OrganisationId,
                                             ActorOrganisationName = a.Organisation.Name,
                                             RetrievalRequestId = a.RetrievalRequestId,
                                             Details = (a.Action == AuditAction.DataRetrieved && a.RetrievalRequest!.TargetOrganisationId != orgId) ? null : a.Details
                                         })
                                         .ToListAsync();

        return Ok(logs);
    }
}