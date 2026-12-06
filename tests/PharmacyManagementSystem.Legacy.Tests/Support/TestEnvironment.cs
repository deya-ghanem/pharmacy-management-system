using System.Runtime.CompilerServices;
using PharmacyManagementSystem.Data;

namespace PharmacyManagementSystem.Legacy.Tests.Support;

/// <summary>
/// Safety net: before any test code runs, the legacy Database class is redirected
/// to a throw-away temp folder, so no test can ever open the real pharmacy.db
/// (%LOCALAPPDATA%\PharmacyManagementSystem\pharmacy.db), even by mistake.
/// </summary>
internal static class TestEnvironment
{
    public static readonly string RootDirectory = Path.Combine(
        Path.GetTempPath(), "PharmacyLegacyTests-" + Guid.NewGuid().ToString("N"));

    public static readonly string SafeDefaultDatabasePath = Path.Combine(
        RootDirectory, "module-default", "pharmacy.db");

    [ModuleInitializer]
    internal static void RedirectDatabaseAwayFromProduction()
    {
        Directory.CreateDirectory(RootDirectory);
        Database.UseDatabasePath(SafeDefaultDatabasePath);

        AppDomain.CurrentDomain.ProcessExit += (_, _) =>
        {
            try { Directory.Delete(RootDirectory, recursive: true); }
            catch (Exception) { /* best-effort cleanup of temp files */ }
        };
    }

    /// <summary>Throws if the Database class is not pointing inside the test temp folder.</summary>
    public static void AssertNotProduction()
    {
        string current = Path.GetFullPath(Database.CurrentPath);
        string root = Path.GetFullPath(RootDirectory);

        if (string.Equals(current, Path.GetFullPath(Database.DefaultPath), StringComparison.OrdinalIgnoreCase) ||
            !current.StartsWith(root, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Refusing to run: the legacy Database is not pointing at a temporary test database. " +
                "Current path: " + current);
        }
    }
}
