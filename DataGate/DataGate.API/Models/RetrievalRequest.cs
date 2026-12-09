using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace DataGate.API.Models;

public class RetrievalRequest
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RequestingOrganisationId { get; set; }
    public Organisation RequestingOrganisation { get; set; } = null!;
    public Guid TargetOrganisationId { get; set; }
    public Organisation TargetOrganisation { get; set; } = null!;
    public string Purpose { get; set; } = string.Empty;
    public RetrievalRequestStatus Status { get; set; } = RetrievalRequestStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<RetrievalRequestItem> Items { get; set; } = new List<RetrievalRequestItem>();
    public string Comment { get; set; } = string.Empty;
}