namespace ZimLabs.TableCreator.Internal.Models;

internal sealed record TableRow(
    int Number,
    IReadOnlyList<TableCell> Cells);