using DataGate.API.Constants;
using System.ComponentModel.DataAnnotations;

namespace DataGate.API.DTOs;
public class DataSubjectRequest : IValidatableObject
{
    [Required, StringLength(FieldLimits.FullNameMaxLength, MinimumLength = FieldLimits.FullNameMinLength, ErrorMessage = "Name must be {2}-{1} characters.")]
    public required string FullName { get; set; }
    [StringLength(FieldLimits.SubjectAdditionalInfoMaxLength, ErrorMessage = "Additional info must be max {1} characters.")]
    public string AdditionalInfo { get; set; } = string.Empty;
    public required DateOnly DateOfBirth { get; set; }
    public required Guid GroupId { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (DateOfBirth > DateOnly.FromDateTime(DateTime.UtcNow))
        {
            yield return new ValidationResult("Date of birth cannot be in the future.", new[] { nameof(DateOfBirth) });
        }
    }
}