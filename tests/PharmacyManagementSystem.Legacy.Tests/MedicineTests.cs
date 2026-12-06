using Microsoft.Data.Sqlite;
using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Legacy.Tests.Support;

namespace PharmacyManagementSystem.Legacy.Tests;

/// <summary>
/// Medicine CRUD at the data layer. The input rules the user sees (empty name,
/// date format, ...) live in MainWindow code-behind and are covered by the manual
/// checklist until they move out of the UI in Phase 2.
/// </summary>
public sealed class MedicineTests : IDisposable
{
    private readonly TempDatabase _db = new();

    public void Dispose() => _db.Dispose();

    [Fact]
    public void Added_medicine_round_trips_every_field()
    {
        int id = Meds.Add(Meds.Make(
            name: "Vitamin C", barcode: "V-1", price: 12.5m, quantity: 40, expiry: "2028-03-01"));

        var medicine = Meds.Get(id);

        Assert.True(id > 0);
        Assert.Equal("Vitamin C", medicine.Name);
        Assert.Equal("V-1", medicine.Barcode);
        Assert.Equal(12.5m, medicine.Price);
        Assert.Equal(40, medicine.Quantity);
        Assert.Equal("2028-03-01", medicine.ExpiryDate);
    }

    [Fact]
    public void Ids_are_assigned_in_increasing_order()
    {
        int first = Meds.Add(Meds.Make(barcode: "A"));
        int second = Meds.Add(Meds.Make(barcode: "B"));

        Assert.Equal(first + 1, second);
    }

    [Fact]
    public void Update_changes_every_field()
    {
        int id = Meds.Add(Meds.Make(name: "Old", barcode: "OLD-1", price: 1m, quantity: 1, expiry: "2030-01-01"));

        var updated = Meds.Make(name: "New", barcode: "NEW-1", price: 9.75m, quantity: 55, expiry: "2031-12-31");
        updated.Id = id;
        Database.UpdateMedicine(updated);

        var medicine = Meds.Get(id);
        Assert.Equal("New", medicine.Name);
        Assert.Equal("NEW-1", medicine.Barcode);
        Assert.Equal(9.75m, medicine.Price);
        Assert.Equal(55, medicine.Quantity);
        Assert.Equal("2031-12-31", medicine.ExpiryDate);
    }

    [Fact]
    public void Delete_removes_an_unsold_medicine()
    {
        int id = Meds.Add(Meds.Make(barcode: "DEL-1"));

        Database.DeleteMedicine(id);

        Assert.Empty(Database.GetMedicines());
    }

    [Fact]
    public void Duplicate_barcode_is_rejected_by_the_database()
    {
        Meds.Add(Meds.Make(name: "First", barcode: "DUP-1"));

        var ex = Assert.Throws<SqliteException>(() =>
            Database.AddMedicine(Meds.Make(name: "Second", barcode: "DUP-1")));

        Assert.Equal(19, ex.SqliteErrorCode);
        Assert.Contains("UNIQUE", ex.Message);
        Assert.Equal(1L, RawDb.Count("Medicines"));
    }

    [Fact]
    public void Updating_to_another_medicines_barcode_is_rejected()
    {
        Meds.Add(Meds.Make(barcode: "TAKEN"));
        int id = Meds.Add(Meds.Make(name: "Mine", barcode: "MINE"));

        var change = Meds.Make(name: "Mine", barcode: "TAKEN");
        change.Id = id;

        var ex = Assert.Throws<SqliteException>(() => Database.UpdateMedicine(change));

        Assert.Equal(19, ex.SqliteErrorCode);
        Assert.Equal("MINE", Meds.Get(id).Barcode);
    }

    [Fact]
    public void Negative_price_is_rejected_by_the_database()
    {
        var ex = Assert.Throws<SqliteException>(() =>
            Database.AddMedicine(Meds.Make(barcode: "NEG-P", price: -1m)));

        Assert.Equal(19, ex.SqliteErrorCode);
        Assert.Contains("CHECK", ex.Message);
        Assert.Empty(Database.GetMedicines());
    }

    [Fact]
    public void Negative_quantity_is_rejected_by_the_database()
    {
        var ex = Assert.Throws<SqliteException>(() =>
            Database.AddMedicine(Meds.Make(barcode: "NEG-Q", quantity: -1)));

        Assert.Equal(19, ex.SqliteErrorCode);
        Assert.Contains("CHECK", ex.Message);
        Assert.Empty(Database.GetMedicines());
    }

    [Fact]
    public void Zero_price_and_zero_quantity_are_accepted()
    {
        int id = Meds.Add(Meds.Make(barcode: "ZERO", price: 0m, quantity: 0));

        var medicine = Meds.Get(id);
        Assert.Equal(0m, medicine.Price);
        Assert.Equal(0, medicine.Quantity);
    }

    [Fact]
    public void Update_or_delete_of_a_missing_id_does_nothing_and_does_not_throw()
    {
        int id = Meds.Add(Meds.Make(barcode: "KEEP"));

        var ghost = Meds.Make(name: "Ghost", barcode: "GHOST");
        ghost.Id = id + 1000;
        Database.UpdateMedicine(ghost);
        Database.DeleteMedicine(id + 1000);

        var all = Database.GetMedicines();
        Assert.Equal(id, all.Single().Id);
        Assert.Equal("KEEP", all.Single().Barcode);
    }

    // ---- Known behaviours: documented as they are TODAY; some will change on purpose. ----

    [Fact]
    [Trait("Category", "KnownBehavior")]
    public void Database_does_not_enforce_a_non_empty_name_or_an_expiry_date_format()
    {
        // Validation exists only in MainWindow.ValidateMedicine. Phase 2 moves it into the
        // domain so every entry point is protected.
        int id = Meds.Add(Meds.Make(name: "", barcode: "LAX-1", expiry: "not-a-date"));

        var medicine = Meds.Get(id);
        Assert.Equal("", medicine.Name);
        Assert.Equal("not-a-date", medicine.ExpiryDate);
    }

    [Fact]
    [Trait("Category", "KnownBehavior")]
    public void Barcode_uniqueness_is_case_sensitive()
    {
        // The UI search is case-insensitive, but the UNIQUE constraint is not.
        Meds.Add(Meds.Make(barcode: "abc-1"));
        Meds.Add(Meds.Make(barcode: "ABC-1"));

        Assert.Equal(2L, RawDb.Count("Medicines"));
    }
}
