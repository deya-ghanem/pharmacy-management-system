using PharmacyManagementSystem.Data;
using PharmacyManagementSystem.Legacy.Tests.Support;

namespace PharmacyManagementSystem.Legacy.Tests;

/// <summary>Pins WHERE the application keeps its data, and proves tests cannot touch it.</summary>
public class DatabasePathTests
{
    [Fact]
    public void Production_database_location_is_unchanged()
    {
        string expected = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "PharmacyManagementSystem",
            "pharmacy.db");

        Assert.Equal(expected, Database.DefaultPath);
    }

    [Fact]
    public void Tests_are_redirected_away_from_the_production_database()
    {
        Assert.NotEqual(Database.DefaultPath, Database.CurrentPath);
        TestEnvironment.AssertNotProduction();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Blank_database_path_is_rejected(string path)
    {
        string before = Database.CurrentPath;

        Assert.Throws<ArgumentException>(() => Database.UseDatabasePath(path));

        Assert.Equal(before, Database.CurrentPath);
    }

    [Fact]
    public void Initialize_creates_the_database_file_and_missing_parent_folders()
    {
        using var db = new TempDatabase(initialize: false, relativeFile: Path.Combine("nested", "deeper", "pharmacy.db"));

        Assert.False(File.Exists(db.FilePath));

        Database.Initialize();

        Assert.True(File.Exists(db.FilePath));
    }
}
