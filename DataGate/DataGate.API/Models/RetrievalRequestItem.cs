namespace DataGate.API.Models;

public class RetrievalRequestItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid RetrievalRequestId { get; set; }
    public RetrievalRequest RetrievalRequest { get; set; } = null!;
    public Guid DataSubjectId { get; set; }
    public DataSubject DataSubject { get; set; } = null!;
}