using ZimLabs.TableCreator.Enums;
using ZimLabs.TableCreator.Internal.Models;

namespace ZimLabs.TableCreator.Internal.Rendering;

/// <summary>
/// Provides functionality for determining the rendering widths required by table columns based on
/// column headers, alignment settings, and row cell values.
/// </summary>
internal class ColumnWidthCalculator
{
    /// <summary>
    /// Calculates the required rendering width for each column in the specified table.
    /// </summary>
    /// <param name="table">The table model containing the column definitions and row data to evaluate.</param>
    /// <returns>A read-only list of column width information based on each column header and its cell values.</returns>
    public static IReadOnlyList<ColumnWidth> Calculate(TableModel table)
    {
        return
        [
            .. table.Columns
                .Select(column =>
                {
                    var headerLength = column.DisplayName.Length;

                    var maxCellLength = table.Rows
                        .SelectMany(row => row.Cells)
                        .Where(cell => cell.ColumnName.Equals(column.Name, StringComparison.Ordinal))
                        .Select(cell => cell.Value.Length)
                        .DefaultIfEmpty(0)
                        .Max();

                    return new ColumnWidth(
                        column.Name,
                        column.DisplayName,
                        Math.Max(headerLength, maxCellLength),
                        column.Align);
                })
        ];
    }

    
}