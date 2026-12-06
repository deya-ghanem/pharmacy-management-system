using System.Globalization;
using Microsoft.Data.Sqlite;
using PharmacyManagementSystem.Data;

namespace PharmacyManagementSystem.Legacy.Tests.Support;

/// <summary>Direct SQL access so tests can inspect tables without using the code under test.</summary>
internal static class RawDb
{
    private static SqliteConnection Open(string? path)
    {
        var connection = new SqliteConnection(
            $"Data Source={path ?? Database.CurrentPath};Foreign Keys=True");
        connection.Open();
        return connection;
    }

    public static void Exec(string sql, string? path = null)
    {
        using var connection = Open(path);
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }

    public static T Scalar<T>(string sql, string? path = null)
    {
        using var connection = Open(path);
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        object? value = command.ExecuteScalar();

        if (value is null || value is DBNull)
            return default!;

        return (T)Convert.ChangeType(value, typeof(T), CultureInfo.InvariantCulture);
    }

    public static long Count(string table, string? path = null) =>
        Scalar<long>($"SELECT COUNT(*) FROM {table}", path);

    /// <summary>Reads a REAL column the same way Database.cs does (double to decimal).</summary>
    public static decimal Decimal(string sql, string? path = null) =>
        Convert.ToDecimal(Scalar<double>(sql, path));

    public static List<object?[]> Rows(string sql, string? path = null)
    {
        var rows = new List<object?[]>();

        using var connection = Open(path);
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            var row = new object?[reader.FieldCount];
            for (int i = 0; i < reader.FieldCount; i++)
            {
                row[i] = reader.IsDBNull(i) ? null : reader.GetValue(i);
            }
            rows.Add(row);
        }

        return rows;
    }

    /// <summary>All rows of a table as culture-independent text lines, ordered by Id.</summary>
    public static List<string> Dump(string table, string? path = null)
    {
        var lines = new List<string>();
        foreach (object?[] row in Rows($"SELECT * FROM {table} ORDER BY Id", path))
        {
            lines.Add(string.Join("|", row.Select(Format)));
        }
        return lines;
    }

    private static string Format(object? value) =>
        value is null ? "NULL" : Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
}
