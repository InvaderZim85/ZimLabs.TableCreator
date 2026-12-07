namespace ZimLabs.TableCreator.Internal.Models;

internal sealed record TableModel(
    IReadOnlyList<TableColumn> Columns,
    IReadOnlyList<TableRow> Rows);