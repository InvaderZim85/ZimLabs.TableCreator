namespace ZimLabs.TableCreator.Internal.Formatting;

/// <summary>
/// Provides helper methods for formatting field values according to CSV escaping rules.
/// </summary>
/// <remarks>
/// Values are escaped when they contain the configured delimiter, quotation marks, or line break characters.
/// Escaped values are enclosed in quotation marks, and embedded quotation marks are represented by doubled quotation marks.
/// </remarks>
internal static class DelimitedTextEscaper
{
    /// <summary>
    /// Escapes a value for CSV output by enclosing it in quotes when required and doubling embedded quote characters.
    /// </summary>
    /// <param name="value">The value to escape.</param>
    /// <param name="delimiter">The delimiter used to separate CSV fields.</param>
    /// <param name="forceQuotes">A value indicating whether the returned value should always be enclosed in quotes.</param>
    /// <returns>The escaped CSV value.</returns>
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