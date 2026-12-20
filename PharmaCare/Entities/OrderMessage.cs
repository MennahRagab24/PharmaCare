namespace PharmaCare.Entities;

public class OrderMessage
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public string Sender { get; set; } = "patient";
    public string Content { get; set; } = string.Empty;
    public DateTime SentAt { get; set; } = DateTime.UtcNow;

    public Order Order { get; set; } = null!;
}
