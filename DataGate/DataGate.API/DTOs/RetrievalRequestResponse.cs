using DataGate.API.Models;

namespace DataGate.API.DTOs;
public class RetrievalRequestResponse
{
    public required Guid Id { get; set; }
    public string Comment { get; set; } = string.Empty;
    public required RetrievalRequestStatus Status { get; set; }
    public required DateTime CreatedAt { get; set; }
    public required Guid RequestingOrganisationId { get; set; }
    public required string RequestingOrganisationName { get; set; }
    public required Guid TargetOrganisationId { get; set; }
    public required string TargetOrganisationName { get; set; }
    public required Guid GroupId { get; set; }
    public required string GroupName { get; set; }
    public required int MemberCount { get; set; }
    public DateTime? DecidedAt { get; set; }
    public string DecisionComment { get; set; } = string.Empty;
    public DateTime? RevokedAt { get; set; }
}