namespace PharmaCare.Entities;

public class PharmacyStock
{
    public Guid PharmacyId { get; set; }
    public Guid MedicineId { get; set; }
    public int Quantity { get; set; }

    public Pharmacy Pharmacy { get; set; } = null!;
    public Medicine Medicine { get; set; } = null!;
}