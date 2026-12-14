using DataGate.API.Data;
using DataGate.API.Models;

namespace DataGate.API.Services;
public class AuditService
{
    private readonly DataGateDbContext _dbContext;
    public AuditService(DataGateDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public void Record(Guid organisationId, AuditAction action, Guid? retrievalRequestId = null, string? details = null)
    {

        AuditLog log = new AuditLog
        {
            OrganisationId = organisationId,
            RetrievalRequestId = retrievalRequestId,
            Action = action,
            Details = (string.IsNullOrWhiteSpace(details)) ? null : details
        };
        _dbContext.AuditLogs.Add(log);
    }
}