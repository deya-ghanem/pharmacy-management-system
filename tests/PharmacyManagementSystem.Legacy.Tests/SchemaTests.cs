using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Legacy.Tests.Support;

namespace PharmacyManagementSystem.Legacy.Tests;

/// <summary>Pins the v0 database schema that real user databases already have.</summary>
public sealed class SchemaTests : IDisposable
{
    private readonly TempDatabase _db = new();

    public void Dispose() => _db.Dispose();

    [Fact]
    public void Initialize_creates_exactly_the_three_v0_tables()
    {
        var tables = RawDb.Rows(
                "SELECT name FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%' ORDER BY name")
            .Select(r => (string)r[0]!)
            .ToList();

        Assert.Equal(new[] { "Medicines", "SaleItems", "Sales" }, tables);
    }

    [Theory]
    [InlineData("Medicines", "Id:INTEGER:0:1,Name:TEXT:1:0,Barcode:TEXT:1:0,Price:REAL:1:0,Quantity:INTEGER:1:0,ExpiryDate:TEXT:1:0")]
    [InlineData("Sales", "Id:INTEGER:0:1,SaleDate:TEXT:1:0,Total:REAL:1:0")]
    [InlineData("SaleItems", "Id:INTEGER:0:1,SaleId:INTEGER:1:0,MedicineId:INTEGER:1:0,Quantity:INTEGER:1:0,UnitPrice:REAL:1:0")]
    public void Table_columns_match_v0(string table, string expectedColumns)
    {
        // name:type:notnull:primarykey
        string actual = string.Join(",",
            RawDb.Rows($"PRAGMA table_info({table})")
                 .Select(r => $"{r[1]}:{r[2]}:{r[3]}:{r[5]}"));

        Assert.Equal(expectedColumns, actual);
    }

    [Fact]
    public void Barcode_is_protected_by_a_unique_index()
    {
        var indexes = RawDb.Rows("PRAGMA index_list(Medicines)");

        Assert.Contains(indexes, r => Convert.ToInt64(r[2]) == 1);
    }

    [Fact]
    public void SaleItems_references_Sales_and_Medicines()
    {
        var foreignKeys = RawDb.Rows("PRAGMA foreign_key_list(SaleItems)")
            .Select(r => $"{r[3]}->{r[2]}.{r[4]}")
            .OrderBy(s => s, StringComparer.Ordinal)
            .ToList();

        Assert.Equal(new[] { "MedicineId->Medicines.Id", "SaleId->Sales.Id" }, foreignKeys);
    }

    [Fact]
    public void Initialize_is_idempotent_and_keeps_existing_data()
    {
        int id = Meds.Add(Meds.Make(name: "Keep Me", barcode: "K-1", price: 12.5m, quantity: 7));

        Database.Initialize();
        Database.Initialize();

        var medicine = Meds.Get(id);
        Assert.Equal("Keep Me", medicine.Name);
        Assert.Equal(12.5m, medicine.Price);
        Assert.Equal(7, medicine.Quantity);
        Assert.Equal(1L, RawDb.Count("Medicines"));
    }

    [Fact]
    public void Fresh_database_has_the_same_schema_as_the_v0_fixture()
    {
        using var fixture = new TempDatabase(initialize: false, copyFrom: FixtureFiles.Database);
        string fixturePath = fixture.FilePath;

        // _db (created by Initialize) is the one the tests above inspected; compare by path.
        Assert.Equal(Signature(fixturePath), Signature(_db.FilePath));
    }

    private static List<string> Signature(string path)
    {
        var lines = new List<string>();

        foreach (string table in new[] { "Medicines", "Sales", "SaleItems" })
        {
            foreach (var r in RawDb.Rows($"PRAGMA table_info({table})", path))
                lines.Add($"{table}.column {r[1]}:{r[2]}:{r[3]}:{r[4]}:{r[5]}");

            foreach (var r in RawDb.Rows($"PRAGMA foreign_key_list({table})", path))
                lines.Add($"{table}.fk {r[3]}->{r[2]}.{r[4]} update={r[5]} delete={r[6]}");

            foreach (var r in RawDb.Rows($"PRAGMA index_list({table})", path))
                lines.Add($"{table}.index unique={r[2]} origin={r[3]}");
        }

        return lines;
    }
}
