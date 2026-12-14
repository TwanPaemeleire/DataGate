using DataGate.API.Models;

namespace DataGate.API.DTOs;
public class AuditLogResponse
{
    public required Guid Id { get; set; }
    public required AuditAction Action { get; set; }
    public required DateTime CreatedAt { get; set; }
    public required Guid ActorOrganisationId { get; set; }
    public required string ActorOrganisationName { get; set; }
    public Guid? RetrievalRequestId { get; set; }
    public string? Details { get; set; }
}