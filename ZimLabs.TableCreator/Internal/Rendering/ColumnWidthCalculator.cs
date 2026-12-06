using ZimLabs.TableCreator.Enums;
using ZimLabs.TableCreator.Internal.Models;

namespace ZimLabs.TableCreator.Internal.Rendering;

internal class ColumnWidthCalculator
{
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
    
    internal sealed record ColumnWidth(
        string ColumnName,
        string DisplayName,
        int Width,
        TextAlign Align);
}