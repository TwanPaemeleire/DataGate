using DataGate.API.Constants;
using System.ComponentModel.DataAnnotations;

namespace DataGate.API.DTOs;
public class CreateRetrievalRequestRequest
{
    public required Guid GroupId { get; set; }
    [StringLength(FieldLimits.RequestCommentMaxLength, ErrorMessage = "Comments must be max {1} characters.")]
    public string Comment { get; set; } = string.Empty;
}