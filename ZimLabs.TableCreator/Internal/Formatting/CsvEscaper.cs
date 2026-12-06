namespace ZimLabs.TableCreator.Internal.Formatting;

internal static class CsvEscaper
{
    /// <summary>
    /// Escapes a value for CSV output by enclosing it in quotes when required and doubling embedded quote characters.
    /// </summary>
    /// <param name="value">The value to escape.</param>
    /// <param name="delimiter">The delimiter used to separate CSV fields.</param>
    /// <param name="forceQuotes">A value indicating whether the returned value should always be enclosed in quotes.</param>
    /// <return>The escaped CSV value.</return>
    public static string Escape(string value, string delimiter, bool forceQuotes = false)
    {
        var requiresQuotes =
            forceQuotes ||
            value.Contains(delimiter, StringComparison.Ordinal) ||
            value.Contains('"') ||
            value.Contains('\r') ||
            value.Contains('\n');

        return requiresQuotes
            ? $"\"{value.Replace("\"", "\"\"")}\""
            : value;
    }
}