using DataGate.API.Constants;
using System.ComponentModel.DataAnnotations;

namespace DataGate.API.DTOs;

public class RegisterRequest
{
    [Required, StringLength(FieldLimits.UsernameMaxLength, MinimumLength = FieldLimits.UsernameMinLength, ErrorMessage = "Username must be {2}-{1} characters.")]
    public required string UserName { get; set; }
    [Required, StringLength(FieldLimits.OrganisationNameMaxLength, MinimumLength = FieldLimits.OrganisationNameMinLength, ErrorMessage = "Organisation name must be {2}-{1} characters.")]
    public required string OrganisationName { get; set; }
    [Required, MaxLength(FieldLimits.PasswordMaxLength, ErrorMessage = "Password must be max {1} characters.")]
    public required string Password { get; set; }
}