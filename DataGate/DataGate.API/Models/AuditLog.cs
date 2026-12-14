namespace DataGate.API.Models;

public class AuditLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrganisationId { get; set; }
    public Organisation Organisation { get; set; } = null!;
    public Guid? RetrievalRequestId { get; set; }
    public RetrievalRequest? RetrievalRequest { get; set; }
    public required AuditAction Action { get; set; }
    public string? Details { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}