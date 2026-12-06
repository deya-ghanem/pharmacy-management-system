using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Legacy.Tests.Support;

namespace PharmacyManagementSystem.Legacy.Tests;

/// <summary>
/// Real users already have a pharmacy.db. These tests open a COPY of the synthetic v0
/// fixture and run what the app does on startup, proving existing data is left intact.
/// </summary>
public sealed class ExistingDatabaseTests : IDisposable
{
    private readonly TempDatabase _db = new(initialize: false, copyFrom: FixtureFiles.Database);

    public void Dispose() => _db.Dispose();

    private static readonly string[] ExpectedMedicines =
    {
        "1|Paracetamol|100001|27|98|2027-06-15",
        "2|Amoxicillin|100002|45|50|2027-09-20",
        "3|Ibuprofen|100003|30|75|2028-01-10",
        "4|Vitamin C|100004|12.5|40|2028-03-01"
    };

    private static List<string> CurrentMedicines() =>
        Database.GetMedicines()
            .OrderBy(m => m.Id)
            .Select(m => FormattableString.Invariant(
                $"{m.Id}|{m.Name}|{m.Barcode}|{m.Price}|{m.Quantity}|{m.ExpiryDate}"))
            .ToList();

    [Fact]
    public void Startup_sequence_leaves_existing_data_untouched()
    {
        // MainWindow constructor: Initialize(), SeedMedicines(), LoadMedicines().
        Database.Initialize();
        Database.SeedMedicines();

        Assert.Equal(ExpectedMedicines, CurrentMedicines());
        Assert.Equal(new[] { "1|2026-11-30 22:15:00|54" }, RawDb.Dump("Sales"));
        Assert.Equal(new[] { "1|1|1|2|27" }, RawDb.Dump("SaleItems"));
    }

    [Fact]
    public void Existing_database_passes_integrity_and_foreign_key_checks()
    {
        Database.Initialize();

        Assert.Equal("ok", RawDb.Scalar<string>("PRAGMA integrity_check"));
        Assert.Empty(RawDb.Rows("PRAGMA foreign_key_check"));
    }

    [Fact]
    public void Week7_scenario_sell_two_paracetamol_on_an_existing_database()
    {
        // Week 7 evidence R05/R06: Paracetamol at 27.00, sell 2, total 54.00, stock 98 -> 96.
        Database.Initialize();
        Database.SeedMedicines();

        Database.CreateSale(medicineId: 1, quantity: 2);

        Assert.Equal(96, Meds.Get(1).Quantity);
        Assert.Equal(2L, RawDb.Count("Sales"));
        Assert.Equal(2L, RawDb.Count("SaleItems"));
        Assert.Equal(54m, RawDb.Decimal("SELECT Total FROM Sales ORDER BY Id DESC LIMIT 1"));

        // Simulate closing and reopening the application.
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        Database.Initialize();
        Assert.Equal(96, Meds.Get(1).Quantity);
    }

    [Fact]
    public void Fixture_database_matches_the_sql_script_it_was_generated_from()
    {
        // Guards against the committed binary and its SQL source drifting apart.
        string rebuiltPath = Path.Combine(_db.FolderPath, "rebuilt.db");
        RawDb.Exec(File.ReadAllText(FixtureFiles.Script), rebuiltPath);

        foreach (string table in new[] { "Medicines", "Sales", "SaleItems" })
        {
            Assert.Equal(RawDb.Dump(table, rebuiltPath), RawDb.Dump(table, _db.FilePath));
        }
    }
}
