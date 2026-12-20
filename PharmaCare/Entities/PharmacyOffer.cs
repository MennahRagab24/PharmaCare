namespace PharmaCare.Entities;

public class PharmacyOffer
{
    public Guid Id { get; set; }
    public Guid RequestId { get; set; }
    public Guid PharmacyId { get; set; }
    public int CompletenessPct { get; set; }
    public decimal TotalPrice { get; set; }
    public int? DeliveryMinutes { get; set; }
    public decimal DistanceKm { get; set; }
    public string DeliveryOption { get; set; } = "pickup";
    public string Status { get; set; } = "pending";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string AnsweredBy { get; set; } = "pharmacist";

    public MedicineRequest Request { get; set; } = null!;
    public Pharmacy Pharmacy { get; set; } = null!;
    public ICollection<OfferItem> Items { get; set; } = new List<OfferItem>();
    public Order? Order { get; set; }
}
