namespace DataGate.API.DTOs;
public class DataSubjectRequest
{
    public required string FullName { get; set; }
    public string AdditionalInfo { get; set; } = string.Empty;
    public required DateOnly DateOfBirth { get; set; }
    public required Guid GroupId { get; set; }
}