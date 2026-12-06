using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Legacy.Tests.Support;

namespace PharmacyManagementSystem.Legacy.Tests;

/// <summary>The demo data that Database.SeedMedicines() inserts at startup.</summary>
public sealed class SeedTests : IDisposable
{
    private readonly TempDatabase _db = new();

    public void Dispose() => _db.Dispose();

    private static List<string> Describe() =>
        Database.GetMedicines()
            .OrderBy(m => m.Id)
            .Select(m => FormattableString.Invariant(
                $"{m.Name}|{m.Barcode}|{m.Price}|{m.Quantity}|{m.ExpiryDate}"))
            .ToList();

    [Fact]
    public void Seed_on_an_empty_database_inserts_three_demo_medicines()
    {
        Database.SeedMedicines();

        Assert.Equal(
            new[]
            {
                "Paracetamol|100001|25|100|2027-06-15",
                "Amoxicillin|100002|45|50|2027-09-20",
                "Ibuprofen|100003|30|75|2028-01-10"
            },
            Describe());
    }

    [Fact]
    public void Seed_does_nothing_when_medicines_already_exist()
    {
        Meds.Add(Meds.Make(barcode: "EXISTING"));

        Database.SeedMedicines();
        Database.SeedMedicines();

        Assert.Equal(1L, RawDb.Count("Medicines"));
    }

    [Fact]
    [Trait("Category", "KnownBehavior")]
    [Trait("WillChange", "Phase2c")]
    public void Seed_runs_again_if_every_medicine_is_deleted()
    {
        // Today the demo data comes back whenever the table is empty. This is a known
        // defect for real pharmacies; the planned fix is to seed only on first creation.
        Database.SeedMedicines();
        foreach (var medicine in Database.GetMedicines())
            Database.DeleteMedicine(medicine.Id);
        Assert.Empty(Database.GetMedicines());

        Database.SeedMedicines();

        Assert.Equal(3, Database.GetMedicines().Count);
    }
}
