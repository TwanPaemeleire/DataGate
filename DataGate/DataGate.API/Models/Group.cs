namespace DataGate.API.Models;
public class Group
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required Guid OrganisationId { get; set; }
    public Organisation Organisation { get; set; } = null!;
    public required string Name { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}