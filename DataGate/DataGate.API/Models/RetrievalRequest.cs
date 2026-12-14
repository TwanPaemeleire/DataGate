using System.ComponentModel.DataAnnotations;

namespace DataGate.API.Models;

public class RetrievalRequest
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required Guid RequestingOrganisationId { get; set; }
    public Organisation RequestingOrganisation { get; set; } = null!;
    public required Guid TargetOrganisationId { get; set; }
    public Organisation TargetOrganisation { get; set; } = null!;
    public RetrievalRequestStatus Status { get; set; } = RetrievalRequestStatus.Pending;
    public DateTime? DecidedAt { get; set; }
    public DateTime? RevokedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public required Guid GroupId { get; set; }
    public Group Group { get; set; } = null!;
    public string Comment { get; set; } = string.Empty;
    public string DecisionComment { get; set; } = string.Empty;

    [Timestamp]
    public uint Version { get; set; }
}