using ZimLabs.TableCreator.Enums;

namespace ZimLabs.TableCreator.Internal.Models;

/// <summary>
/// Represents the calculated rendering metadata for a table column, including its source name,
/// display label, required width, and text alignment.
/// </summary>
/// <param name="ColumnName">The column name used to associate table cells with the column.</param>
/// <param name="DisplayName">The display label rendered in the table header.</param>
/// <param name="Width">The calculated width required to render the header and cell values.</param>
/// <param name="Align">The text alignment applied when rendering values in the column.</param>
internal sealed record ColumnWidth(
    string ColumnName,
    string DisplayName,
    int Width,
    TextAlign Align);