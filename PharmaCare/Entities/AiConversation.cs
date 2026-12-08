namespace PharmaCare.Entities;

public class AiConversation
{
    public Guid Id { get; set; }
    public Guid PatientId { get; set; }
    public string Kind { get; set; } = "drug_info";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Patient Patient { get; set; } = null!;
    public ICollection<AiMessage> Messages { get; set; } = new List<AiMessage>();
}
