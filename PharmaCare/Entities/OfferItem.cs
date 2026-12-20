namespace PharmaCare.Entities;

public class OfferItem
{
    public Guid Id { get; set; }
    public Guid OfferId { get; set; }
    public Guid RequestItemId { get; set; }
    public bool Available { get; set; }
    public decimal? UnitPrice { get; set; }
    public Guid? SubstituteMedicineId { get; set; }

    public PharmacyOffer Offer { get; set; } = null!;
    public RequestItem RequestItem { get; set; } = null!;
    public Medicine? SubstituteMedicine { get; set; }
}
