namespace ZimLabs.TableCreator.Internal.Models;

/// <summary>
/// Represents a formatted value associated with a table column.
/// </summary>
/// <param name="ColumnName">The name of the column containing the value.</param>
/// <param name="Value">The formatted text value of the cell.</param>
internal sealed record TableCell(
    string ColumnName,
    string Value);