namespace PharmaCare.Entities;

public class RequestItem
{
    public Guid Id { get; set; }
    public Guid RequestId { get; set; }
    public Guid? MedicineId { get; set; }
    public string? FreeTextName { get; set; }
    public int Quantity { get; set; }
    public decimal? OcrConfidence { get; set; }
    public string ReviewStatus { get; set; } = "auto";
    public DateTime? ReviewedAt { get; set; }
    public Guid? ReviewedByUserId { get; set; }

    public MedicineRequest Request { get; set; } = null!;
    public Medicine? Medicine { get; set; }
    public ApplicationUser? ReviewedByUser { get; set; }
    public ICollection<OfferItem> OfferItems { get; set; } = new List<OfferItem>();
}
