using DataGate.API.Constants;
using System.ComponentModel.DataAnnotations;

namespace DataGate.API.DTOs;
public class LoginRequest
{
    [Required, MaxLength(FieldLimits.UsernameMaxLength)]
    public required string UserName { get; set; }
    [Required, MaxLength(FieldLimits.PasswordMaxLength)]
    public required string Password { get; set; }
}