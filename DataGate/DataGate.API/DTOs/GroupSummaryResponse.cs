namespace DataGate.API.DTOs;
public class GroupSummaryResponse
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required int MembersCount { get; set; }
}