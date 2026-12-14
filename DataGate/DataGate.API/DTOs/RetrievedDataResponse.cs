namespace DataGate.API.DTOs;
public class RetrievedDataResponse
{
    public required Guid RequestId { get; set; }
    public required string GroupName { get; set; }
    public required string TargetOrganisationName { get; set; }
    public required DateTime RetrievedAt { get; set; }
    public List<SharedDataSubjectResponse> Subjects { get; set; } = [];
}