using System.Text;

using ZimLabs.TableCreator.Abstractions;
using ZimLabs.TableCreator.Enums;
using ZimLabs.TableCreator.Internal.Models;
using ZimLabs.TableCreator.Options;

namespace ZimLabs.TableCreator.Internal.Rendering;

internal sealed class AsciiTableRenderer : ITableRenderer
{
    /// <inheritdoc />
    public string Render(TableModel table, TableCreatorOptions options)
    {
        ArgumentNullException.ThrowIfNull(table);
        ArgumentNullException.ThrowIfNull(options);

        var widths = ColumnWidthCalculator.Calculate(table);
        var rowNumberWidth = GetRowNumberWidth(table);

        var builder = new StringBuilder();

        builder.AppendLine(RenderSeparator(widths, options.PrintLineNumbers, rowNumberWidth));
        builder.AppendLine(RenderHeader(widths, options.PrintLineNumbers, rowNumberWidth));
        builder.AppendLine(RenderSeparator(widths, options.PrintLineNumbers, rowNumberWidth));

        foreach (var row in table.Rows)
            builder.AppendLine(RenderRow(row, widths, options.PrintLineNumbers, rowNumberWidth));
        
        builder.AppendLine(RenderSeparator(widths, options.PrintLineNumbers, rowNumberWidth));

        return builder.ToString();
    }

    private static int GetRowNumberWidth(TableModel table)
    {
        var maxRowNumber = table.Rows.Count == 0
            ? 0
            : table.Rows.Max(row => row.Number);

        return Math.Max("Row".Length, maxRowNumber.ToString().Length);
    }

    private static string RenderSeparator(
        IReadOnlyList<ColumnWidthCalculator.ColumnWidth> widths,
        bool printLineNumbers,
        int rowNumberWidth)
    {
        var builder = new StringBuilder();

        builder.Append('|');

        if (printLineNumbers)
        {
            builder
                .Append('-', rowNumberWidth + 2)
                .Append('+');
        }

        foreach (var width in widths)
        {
            builder
                .Append('-', width.Width + 2)
                .Append('+');
        }

        return builder.ToString();
    }
    
    private static string RenderHeader(
        IReadOnlyList<ColumnWidthCalculator.ColumnWidth> widths,
        bool printLineNumbers,
        int rowNumberWidth)
    {
        var builder = new StringBuilder();

        builder.Append('|');

        if (printLineNumbers)
        {
            builder
                .Append(' ')
                .Append("Row".PadRight(rowNumberWidth))
                .Append(' ');
        }

        foreach (var width in widths)
        {
            builder
                .Append(' ')
                .Append(width.DisplayName.PadRight(width.Width))
                .Append(" |");
        }

        return builder.ToString();
    }
    
    private static string RenderRow(
        TableRow row,
        IReadOnlyList<ColumnWidthCalculator.ColumnWidth> widths,
        bool printLineNumbers,
        int rowNumberWidth)
    {
        var builder = new StringBuilder();

        builder.Append('|');

        if (printLineNumbers)
        {
            builder
                .Append(' ')
                .Append(row.Number.ToString().PadLeft(rowNumberWidth))
                .Append(' ');
        }

        foreach (var width in widths)
        {
            var cellValue = row.Cells
                .FirstOrDefault(cell => cell.ColumnName.Equals(width.ColumnName, StringComparison.Ordinal))
                ?.Value ?? string.Empty;

            builder
                .Append(' ')
                .Append(Align(cellValue, width.Width, width.Align))
                .Append(' ');
        }

        return builder.ToString();
    }
    
    private static string Align(string value, int width, TextAlign align)
    {
        return align switch
        {
            TextAlign.Right => value.PadLeft(width),
            TextAlign.Center => PadCenter(value, width),
            _ => value.PadRight(width)
        };
    }
    
    private static string PadCenter(string value, int width)
    {
        if (value.Length >= width)
            return value;

        var totalPadding = width - value.Length;
        var leftPadding = totalPadding / 2;
        var rightPadding = totalPadding - leftPadding;

        return new string(' ', leftPadding) + value + new string(' ', rightPadding);
    }
}