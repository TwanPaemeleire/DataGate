namespace DataGate.API.DTOs;
public class DataSubjectResponse
{
    public required Guid Id { get; set; }
    public required string FullName { get; set; }
    public required DateOnly DateOfBirth { get; set; }
    public string AdditionalInfo { get; set; } = string.Empty;
    public required DateTime CreatedAt { get; set; }
    public required Guid GroupId { get; set; }
}