namespace DataGate.API.DTOs;
public class OrganisationDataResponse
{
    public required Guid OrganisationId { get; set; }
    public required string OrganisationName { get; set; }
    public required string UserName { get; set; }
    public required DateTime CreatedAt { get; set; }
}