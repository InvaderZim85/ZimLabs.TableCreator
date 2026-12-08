namespace ZimLabs.TableCreator.Internal.Models;

/// <summary>
/// Holds the columns and rows that make up a table before rendering.
/// </summary>
/// <param name="Columns">The ordered columns available in the table.</param>
/// <param name="Rows">The data rows containing the table cell values.</param>
internal sealed record TableModel(
    IReadOnlyList<TableColumn> Columns,
    IReadOnlyList<TableRow> Rows);