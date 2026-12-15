using DataGate.API.Constants;
using System.ComponentModel.DataAnnotations;

namespace DataGate.API.DTOs;
public class RejectRevokeRetrievalRequestRequest
{
    [StringLength(FieldLimits.DecisionCommentMaxLength, ErrorMessage = "Decision comments must be max {1} characters.")]
    public string DecisionComment { get; set; } = string.Empty;
}