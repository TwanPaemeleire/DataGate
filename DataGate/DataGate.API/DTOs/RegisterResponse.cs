namespace DataGate.API.DTOs;
public class RegisterResponse
{
    public Guid OrganisationId { get; set; }
    public string OrganisationName { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
}