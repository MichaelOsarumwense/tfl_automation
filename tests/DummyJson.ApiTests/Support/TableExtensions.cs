using System.Globalization;

namespace DummyJson.ApiTests.Support;

/// <summary>Helpers for reading Gherkin data tables with clear errors when a field is missing.</summary>
public static class TableExtensions
{
    /// <summary>Reads a vertical two-column table (<c>| Field | Value |</c>) into a dictionary.</summary>
    public static Dictionary<string, string> ToFieldMap(this DataTable table)
    {
        if (!table.ContainsColumn("Field") || !table.ContainsColumn("Value"))
        {
            throw new ArgumentException("Expected a vertical table with 'Field' and 'Value' columns.", nameof(table));
        }

        return table.Rows.ToDictionary(row => row["Field"], row => row["Value"], StringComparer.OrdinalIgnoreCase);
    }

    public static string Required(this IReadOnlyDictionary<string, string> fields, string name)
        => fields.TryGetValue(name, out var value) && !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException($"The table is missing a value for '{name}'.");

    public static int RequiredInt(this IReadOnlyDictionary<string, string> fields, string name)
        => int.Parse(fields.Required(name), NumberStyles.Integer, CultureInfo.InvariantCulture);

    public static decimal RequiredDecimal(this IReadOnlyDictionary<string, string> fields, string name)
        => decimal.Parse(fields.Required(name), NumberStyles.Number, CultureInfo.InvariantCulture);

    public static int GetInt(this DataTableRow row, string column)
        => int.Parse(row[column], NumberStyles.Integer, CultureInfo.InvariantCulture);

    public static decimal GetDecimal(this DataTableRow row, string column)
        => decimal.Parse(row[column], NumberStyles.Number, CultureInfo.InvariantCulture);
}
