using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Models;

namespace PharmacyManagementSystem.Legacy.Tests.Support;

internal static class Meds
{
    public static Medicine Make(
        string name = "Test Medicine",
        string barcode = "T-0001",
        decimal price = 10m,
        int quantity = 100,
        string expiry = "2030-01-01") =>
        new()
        {
            Name = name,
            Barcode = barcode,
            Price = price,
            Quantity = quantity,
            ExpiryDate = expiry
        };

    /// <summary>Adds a medicine and returns the Id the database assigned.</summary>
    public static int Add(Medicine medicine)
    {
        Database.AddMedicine(medicine);
        return Database.GetMedicines().Single(m => m.Barcode == medicine.Barcode).Id;
    }

    public static Medicine Get(int id) =>
        Database.GetMedicines().Single(m => m.Id == id);
}
