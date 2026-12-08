namespace PharmaCare.Entities;

public class Order
{
    public Guid Id { get; set; }
    public Guid OfferId { get; set; }
    public Guid PatientId { get; set; }
    public Guid PharmacyId { get; set; }
    public string Fulfillment { get; set; } = "pickup";
    public string Status { get; set; } = "confirmed";
    public decimal TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? DeliveryAddressSnapshot { get; set; }

    public PharmacyOffer Offer { get; set; } = null!;
    public Patient Patient { get; set; } = null!;
    public Pharmacy Pharmacy { get; set; } = null!;
    public ICollection<OrderMessage> Messages { get; set; } = new List<OrderMessage>();
}
