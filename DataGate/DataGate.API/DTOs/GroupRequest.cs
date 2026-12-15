using DataGate.API.Constants;
using System.ComponentModel.DataAnnotations;

namespace DataGate.API.DTOs;
public class GroupRequest
{
    [Required, StringLength(FieldLimits.GroupNameMaxLength, MinimumLength = FieldLimits.GroupNameMinLength, ErrorMessage = "Group name must be {2}-{1} characters.")]
    public required string Name { get; set; }
}