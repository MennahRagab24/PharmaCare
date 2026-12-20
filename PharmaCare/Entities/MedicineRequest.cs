namespace PharmaCare.Entities;

public class MedicineRequest
{
    public Guid Id { get; set; }
    public Guid PatientId { get; set; }
    public string Source { get; set; } = "text";
    public string? PrescriptionImageUrl { get; set; }
    public string Status { get; set; } = "broadcasting";
    public decimal CurrentRadiusKm { get; set; } = 5;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Patient Patient { get; set; } = null!;
    public ICollection<RequestItem> Items { get; set; } = new List<RequestItem>();
    public ICollection<RequestBroadcast> Broadcasts { get; set; } = new List<RequestBroadcast>();
    public ICollection<PharmacyOffer> Offers { get; set; } = new List<PharmacyOffer>();
}
