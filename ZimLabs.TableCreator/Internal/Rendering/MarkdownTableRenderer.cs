using System.Text;

using ZimLabs.TableCreator.Abstractions;
using ZimLabs.TableCreator.Enums;
using ZimLabs.TableCreator.Internal.Models;
using ZimLabs.TableCreator.Options;

namespace ZimLabs.TableCreator.Internal.Rendering;

internal sealed class MarkdownTableRenderer : ITableRenderer
{
    public string Render(TableModel table, TableCreatorOptions options)
    {
        ArgumentNullException.ThrowIfNull(table);
        ArgumentNullException.ThrowIfNull(options);

        var widths = ColumnWidthCalculator.Calculate(table);
        var rowNumberWidth = GetRowNumberWidth(table);

        var builder = new StringBuilder();

        builder.AppendLine(RenderHeader(widths, options.PrintLineNumbers, rowNumberWidth));
        builder.AppendLine(RenderSeparator(widths, options.PrintLineNumbers, rowNumberWidth));

        foreach (var row in table.Rows)
            builder.AppendLine(RenderRow(row, widths, options.PrintLineNumbers, rowNumberWidth));

        return builder.ToString();
    }

    private static int GetRowNumberWidth(TableModel table)
    {
        var maxRowNumber = table.Rows.Count == 0
            ? 0
            : table.Rows.Max(row => row.Number);

        return Math.Max("Row".Length, maxRowNumber.ToString().Length);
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
                .Append(" |");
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
                .Append(' ')
                .Append("-:".PadLeft(rowNumberWidth, '-'))
                .Append(" |");
        }

        foreach (var width in widths)
        {
            builder
                .Append(' ')
                .Append(CreateMarkdownSeparator(width.Width, width.Align))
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
                .Append(" |");
        }

        foreach (var width in widths)
        {
            var cellValue = row.Cells
                .FirstOrDefault(cell => cell.ColumnName.Equals(width.ColumnName, StringComparison.Ordinal))
                ?.Value ?? string.Empty;

            builder
                .Append(' ')
                .Append(cellValue.PadRight(width.Width))
                .Append(" |");
        }

        return builder.ToString();
    }

    private static string CreateMarkdownSeparator(int width, TextAlign align)
    {
        return align switch
        {
            TextAlign.Right => "-:".PadLeft(width, '-'),
            TextAlign.Center => width <= 2
                ? ":-:"
                : $":{new string('-', width - 2)}:",
            _ => ":-".PadRight(width, '-')
        };
    }
}