namespace DataGate.API.DTOs;
public class CreateRetrievalRequestRequest
{
    public required Guid GroupId { get; set; }
    public string Comment { get; set; } = string.Empty;
}