namespace DataGate.API.DTOs;
public class GroupResponse
{
    public required Guid Id { get; set; }
    public required string Name { get; set; }
    public required DateTime CreatedAt { get; set; }
    public int MembersCount { get; set; } = 0;
}