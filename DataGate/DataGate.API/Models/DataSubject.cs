namespace DataGate.API.Models;
public class DataSubject
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required Guid OrganisationId { get; set; }
    public Organisation Organisation { get; set; } = null!;
    public required string FullName { get; set; }
    public string AdditionalInfo { get; set; } = string.Empty;
    public required DateOnly DateOfBirth { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public required Guid GroupId { get; set; }
    public Group Group { get; set; } = null!;
}