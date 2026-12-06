using Microsoft.Data.Sqlite;
using PharmacyManagementSystem.Data;

namespace PharmacyManagementSystem.Legacy.Tests.Support;

/// <summary>
/// A temporary database for one test. Points the legacy Database class at it,
/// optionally runs Initialize(), and deletes everything on Dispose.
/// </summary>
internal sealed class TempDatabase : IDisposable
{
    public string FolderPath { get; }
    public string FilePath { get; }

    /// <param name="initialize">Run Database.Initialize() (the app does this at startup).</param>
    /// <param name="copyFrom">Copy an existing database file in first (e.g. the v0 fixture).</param>
    /// <param name="relativeFile">Database file path relative to the temp folder. Parent folders
    /// below the temp folder are NOT pre-created, so Initialize() must create them.</param>
    public TempDatabase(bool initialize = true, string? copyFrom = null, string relativeFile = "pharmacy.db")
    {
        FolderPath = Path.Combine(TestEnvironment.RootDirectory, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(FolderPath);
        FilePath = Path.Combine(FolderPath, relativeFile);

        if (copyFrom is not null)
        {
            File.Copy(copyFrom, FilePath);
            File.SetAttributes(FilePath, FileAttributes.Normal);
        }

        Database.UseDatabasePath(FilePath);
        TestEnvironment.AssertNotProduction();

        if (initialize)
            Database.Initialize();
    }

    public void Dispose()
    {
        // Microsoft.Data.Sqlite pools connections; release file handles before deleting.
        SqliteConnection.ClearAllPools();

        // Never point back at the production path: use the safe module default.
        Database.UseDatabasePath(TestEnvironment.SafeDefaultDatabasePath);

        try { Directory.Delete(FolderPath, recursive: true); }
        catch (IOException) { /* best-effort; the process-exit hook removes the temp root */ }
        catch (UnauthorizedAccessException) { }
    }
}
