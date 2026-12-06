using Microsoft.Data.Sqlite;
using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Legacy.Tests.Support;

namespace PharmacyManagementSystem.Legacy.Tests;

/// <summary>Database.CreateSale(): totals, stock deduction, validation and all-or-nothing behaviour.</summary>
public sealed class SaleTests : IDisposable
{
    private readonly TempDatabase _db = new();

    public void Dispose() => _db.Dispose();

    private static void AssertNothingWasWritten(int medicineId, int expectedStock)
    {
        Assert.Equal(0L, RawDb.Count("Sales"));
        Assert.Equal(0L, RawDb.Count("SaleItems"));
        Assert.Equal(expectedStock, Meds.Get(medicineId).Quantity);
    }

    [Fact]
    public void Sale_reduces_stock_and_records_one_sale_with_one_item()
    {
        // Mirrors the Week 7 evidence: 2 units at 27.00 = 54.00, stock 98 -> 96.
        int id = Meds.Add(Meds.Make(name: "Paracetamol", barcode: "S-1", price: 27m, quantity: 98));

        Database.CreateSale(id, 2);

        Assert.Equal(96, Meds.Get(id).Quantity);
        Assert.Equal(1L, RawDb.Count("Sales"));
        Assert.Equal(1L, RawDb.Count("SaleItems"));
        Assert.Equal(54m, RawDb.Decimal("SELECT Total FROM Sales"));

        var item = RawDb.Rows("SELECT SaleId, MedicineId, Quantity, UnitPrice FROM SaleItems").Single();
        Assert.Equal(RawDb.Scalar<long>("SELECT Id FROM Sales"), Convert.ToInt64(item[0]));
        Assert.Equal((long)id, Convert.ToInt64(item[1]));
        Assert.Equal(2L, Convert.ToInt64(item[2]));
        Assert.Equal(27m, Convert.ToDecimal(item[3]));
    }

    [Fact]
    public void Sale_date_is_stored_as_local_time_text_in_yyyy_MM_dd_HH_mm_ss_form()
    {
        int id = Meds.Add(Meds.Make(barcode: "S-DATE"));

        Database.CreateSale(id, 1);

        Assert.Matches(
            @"^\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}$",
            RawDb.Scalar<string>("SELECT SaleDate FROM Sales"));
    }

    [Fact]
    public void Selling_the_entire_stock_leaves_zero()
    {
        int id = Meds.Add(Meds.Make(barcode: "S-ALL", quantity: 5));

        Database.CreateSale(id, 5);

        Assert.Equal(0, Meds.Get(id).Quantity);
        Assert.Equal(1L, RawDb.Count("Sales"));
    }

    [Fact]
    public void Several_sales_accumulate()
    {
        // Mirrors Week 6: Amoxicillin 50 -> 45 after sales of 2 and 3 units at 45.00 (90 and 135).
        int id = Meds.Add(Meds.Make(name: "Amoxicillin", barcode: "S-ACC", price: 45m, quantity: 50));

        Database.CreateSale(id, 2);
        Database.CreateSale(id, 3);

        Assert.Equal(45, Meds.Get(id).Quantity);
        Assert.Equal(2L, RawDb.Count("Sales"));
        Assert.Equal(2L, RawDb.Count("SaleItems"));
        Assert.Equal(
            new[] { 90m, 135m },
            RawDb.Rows("SELECT Total FROM Sales ORDER BY Id").Select(r => Convert.ToDecimal(r[0])).ToArray());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Zero_or_negative_quantity_is_rejected_and_nothing_changes(int quantity)
    {
        int id = Meds.Add(Meds.Make(barcode: "S-QTY", quantity: 10));

        var ex = Assert.Throws<ArgumentException>(() => Database.CreateSale(id, quantity));

        Assert.Equal("Quantity must be greater than zero.", ex.Message);
        AssertNothingWasWritten(id, 10);
    }

    [Fact]
    public void Insufficient_stock_is_rejected_and_nothing_changes()
    {
        int id = Meds.Add(Meds.Make(barcode: "S-LOW", quantity: 5));

        var ex = Assert.Throws<InvalidOperationException>(() => Database.CreateSale(id, 6));

        Assert.Equal("Insufficient stock.", ex.Message);
        AssertNothingWasWritten(id, 5);
    }

    [Fact]
    public void Unknown_medicine_is_rejected()
    {
        var ex = Assert.Throws<InvalidOperationException>(() => Database.CreateSale(9999, 1));

        Assert.Equal("Medicine not found.", ex.Message);
        Assert.Equal(0L, RawDb.Count("Sales"));
        Assert.Equal(0L, RawDb.Count("SaleItems"));
    }

    [Fact]
    public void A_failure_after_the_sale_rows_are_written_rolls_everything_back()
    {
        // Forced-failure rollback (NFR-02). Week 6 listed this scenario as not yet tested.
        // CreateSale inserts the sale and item first and updates stock last, so a failing
        // stock update proves the earlier inserts are undone as well.
        int id = Meds.Add(Meds.Make(barcode: "S-RB", quantity: 10));
        RawDb.Exec(
            "CREATE TRIGGER fail_stock_update BEFORE UPDATE ON Medicines " +
            "BEGIN SELECT RAISE(ABORT, 'simulated failure'); END;");

        Assert.Throws<SqliteException>(() => Database.CreateSale(id, 3));

        AssertNothingWasWritten(id, 10);
    }

    [Fact]
    public void A_sale_keeps_the_price_that_applied_when_it_was_made()
    {
        int id = Meds.Add(Meds.Make(barcode: "S-SNAP", price: 25m, quantity: 10));
        Database.CreateSale(id, 2);

        var changed = Meds.Get(id);
        changed.Price = 99m;
        Database.UpdateMedicine(changed);

        Assert.Equal(25m, RawDb.Decimal("SELECT UnitPrice FROM SaleItems"));
        Assert.Equal(50m, RawDb.Decimal("SELECT Total FROM Sales"));
    }

    [Fact]
    public void Stock_survives_an_application_restart()
    {
        int id = Meds.Add(Meds.Make(barcode: "S-RESTART", quantity: 100));
        Database.CreateSale(id, 4);

        // What MainWindow does when the app starts again.
        SqliteConnection.ClearAllPools();
        Database.Initialize();
        Database.SeedMedicines();

        Assert.Equal(96, Meds.Get(id).Quantity);
        Assert.Equal(1L, RawDb.Count("Sales"));
    }

    [Fact]
    public void A_medicine_that_has_been_sold_cannot_be_deleted()
    {
        // README: "deleting a medicine that is already referenced by a sale is restricted".
        // The user currently sees the raw SQLite message. Phase 2 replaces this with deactivate.
        int id = Meds.Add(Meds.Make(barcode: "S-FK", quantity: 10));
        Database.CreateSale(id, 1);

        var ex = Assert.Throws<SqliteException>(() => Database.DeleteMedicine(id));

        Assert.Equal(19, ex.SqliteErrorCode);
        Assert.Contains("FOREIGN KEY", ex.Message);
        Assert.Equal(9, Meds.Get(id).Quantity);
    }
}
