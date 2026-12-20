namespace PharmaCare.Entities;

public class RequestBroadcast
{
    public Guid RequestId { get; set; }
    public Guid PharmacyId { get; set; }
    public decimal RadiusKm { get; set; }
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public DateTime? RepliedAt { get; set; }
    public string Status { get; set; } = "sent";

    public MedicineRequest Request { get; set; } = null!;
    public Pharmacy Pharmacy { get; set; } = null!;
}
