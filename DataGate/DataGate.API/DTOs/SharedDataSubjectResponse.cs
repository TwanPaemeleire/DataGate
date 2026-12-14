namespace DataGate.API.DTOs;
public class SharedDataSubjectResponse
{
    public required string FullName { get; set; }
    public required DateOnly DateOfBirth { get; set; }
    public string AdditionalInfo { get; set; } = string.Empty;
}