namespace PharmacyManagementSystem.Legacy.Tests.Support;

internal static class FixtureFiles
{
    private static string Fixture(string name) =>
        Path.Combine(AppContext.BaseDirectory, "Fixtures", name);

    /// <summary>Synthetic v0 database. Tests must copy it (TempDatabase copyFrom), never open it in place.</summary>
    public static string Database => Fixture("v0_baseline_fixture.db");

    /// <summary>The SQL the .db was generated from.</summary>
    public static string Script => Fixture("v0_baseline_fixture.sql");
}
