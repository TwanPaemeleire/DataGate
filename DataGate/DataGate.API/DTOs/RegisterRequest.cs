namespace DataGate.API.DTOs;

public class RegisterRequest
{
    public required string UserName { get; set; }
    public required string OrganisationName { get; set; }
    public required string Password { get; set; }
}