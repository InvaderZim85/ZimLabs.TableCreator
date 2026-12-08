namespace ZimLabs.TableCreator.Internal.Models;

/// <summary>
/// Represents one data row in the internal table model.
/// </summary>
/// <param name="Number">The one-based position of the row in the source data.</param>
/// <param name="Cells">The formatted cells contained in the row.</param>
internal sealed record TableRow(
    int Number,
    IReadOnlyList<TableCell> Cells);