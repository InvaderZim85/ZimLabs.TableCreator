using System.Globalization;

namespace ZimLabs.TableCreator.Internal.Formatting;

/// <summary>
/// Provides utilities for converting raw values into formatted string representations for table cells.
/// </summary>
/// <remarks>
/// Handles null and database null values as empty strings, supports optional format strings, and applies culture-aware formatting when required.
/// </remarks>
internal static class ValueFormatter
{
    /// <summary>
    /// Formats the specified value as a string using the provided format string and culture.
    /// </summary>
    /// <param name="value">The value to format. If the value is null or <see cref="DBNull"/>, an empty string is returned.</param>
    /// <param name="format">The format string to apply. If null, empty, or whitespace, the value is converted using the current culture.</param>
    /// <param name="culture">The culture used when applying the specified format string.</param>
    /// <returns>The formatted string representation of the value, or an empty string if the value is null, <see cref="DBNull"/>, or cannot be converted to a non-null string.</returns>
    public static string Format(object? value, string? format, CultureInfo culture)
    {
        if (value is null or DBNull)
            return string.Empty;

        if (string.IsNullOrWhiteSpace(format))
            return Convert.ToString(value, CultureInfo.CurrentCulture) ?? string.Empty;

        return string.Format(culture, $"{{0:{format}}}", value);
    }
}