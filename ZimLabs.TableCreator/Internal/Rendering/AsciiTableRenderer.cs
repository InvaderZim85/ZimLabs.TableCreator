using System.Text;

using ZimLabs.TableCreator.Abstractions;
using ZimLabs.TableCreator.Enums;
using ZimLabs.TableCreator.Internal.Models;
using ZimLabs.TableCreator.Options.Table;

namespace ZimLabs.TableCreator.Internal.Rendering;

/// <summary>
/// Renders a table model as an ASCII-formatted text table.
/// </summary>
/// <remarks>
/// Produces a plain text representation using column width calculation, separator lines,
/// headers, rows, and optional line numbers based on the provided table creation options.
/// </remarks>
internal sealed class AsciiTableRenderer : ITableRenderer
{
    /// <inheritdoc />
    public string Render(TableModel table, TableCreatorOptions options)
    {
        ArgumentNullException.ThrowIfNull(table);
        ArgumentNullException.ThrowIfNull(options);

        var widths = ColumnWidthCalculator.Calculate(table);
        var rowNumberWidth = GetRowNumberWidth(table, options.RowNumbersColumnName);

        var builder = new StringBuilder();

        builder.AppendLine(RenderSeparator(widths, options.PrintRowNumbers, rowNumberWidth));
        builder.AppendLine(RenderHeader(widths, options.PrintRowNumbers, options.RowNumbersColumnName, rowNumberWidth));
        builder.AppendLine(RenderSeparator(widths, options.PrintRowNumbers, rowNumberWidth));

        foreach (var row in table.Rows)
            builder.AppendLine(RenderRow(row, widths, options.PrintRowNumbers, rowNumberWidth));
        
        builder.AppendLine(RenderSeparator(widths, options.PrintRowNumbers, rowNumberWidth));

        return builder.ToString();
    }

    /// <summary>
    /// Calculates the width required to render the row number column.
    /// </summary>
    /// <param name="table">The table model containing the rows used to determine the maximum row number width.</param>
    /// <param name="rowHeaderName">The header text for the row number column.</param>
    /// <returns>The maximum width needed to display the row header name or the largest row number.</returns>
    private static int GetRowNumberWidth(TableModel table, string rowHeaderName)
    {
        var maxRowNumber = table.Rows.Count == 0
            ? 0
            : table.Rows.Max(row => row.Number);

        return Math.Max(rowHeaderName.Length, maxRowNumber.ToString().Length);
    }

    /// <summary>
    /// Renders a horizontal separator line for the ASCII table.
    /// </summary>
    /// <param name="widths">The calculated widths of the table columns.</param>
    /// <param name="printLineNumbers">A value indicating whether the separator includes the line number column.</param>
    /// <param name="rowNumberWidth">The width reserved for row numbers when line numbers are printed.</param>
    /// <returns>The rendered ASCII separator line.</returns>
    private static string RenderSeparator(
        IReadOnlyList<ColumnWidth> widths,
        bool printLineNumbers,
        int rowNumberWidth)
    {
        var builder = new StringBuilder();

        builder.Append('+');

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

    /// <summary>
    /// Renders the table header row using the specified column widths and optional row-number header.
    /// </summary>
    /// <param name="widths">The calculated widths and display names for the table columns.</param>
    /// <param name="printLineNumbers">A value indicating whether to include the row-number header column.</param>
    /// <param name="rowHeaderName">The text to display in the row-number header column.</param>
    /// <param name="rowNumberWidth">The width to use for the row-number header column.</param>
    /// <returns>The formatted ASCII header row.</returns>
    private static string RenderHeader(
        IReadOnlyList<ColumnWidth> widths,
        bool printLineNumbers,
        string rowHeaderName,
        int rowNumberWidth)
    {
        var builder = new StringBuilder();

        builder.Append('|');

        if (printLineNumbers)
        {
            builder
                .Append(' ')
                .Append(rowHeaderName.PadRight(rowNumberWidth))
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

    /// <summary>
    /// Renders a table row as an ASCII table line using the specified column widths and optional row number.
    /// </summary>
    /// <param name="row">The row containing the row number and cell values to render.</param>
    /// <param name="widths">The calculated column widths and alignment settings used to format each cell.</param>
    /// <param name="printLineNumbers">A value indicating whether the row number should be included in the rendered output.</param>
    /// <param name="rowNumberWidth">The width used to align the row number when line numbers are printed.</param>
    /// <returns>The rendered ASCII representation of the row.</returns>
    private static string RenderRow(
        TableRow row,
        IReadOnlyList<ColumnWidth> widths,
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
                .Append(Align(cellValue, width.Width, width.Align))
                .Append(" |");
        }

        return builder.ToString();
    }

    /// <summary>
    /// Aligns the specified value within the specified width using the requested text alignment.
    /// </summary>
    /// <param name="value">The value to align.</param>
    /// <param name="width">The total width of the resulting string.</param>
    /// <param name="align">The alignment to apply.</param>
    /// <returns>The aligned value padded with spaces to the specified width.</returns>
    private static string Align(string value, int width, TextAlign align)
    {
        return align switch
        {
            TextAlign.Right => value.PadLeft(width),
            TextAlign.Center => PadCenter(value, width),
            _ => value.PadRight(width)
        };
    }

    /// <summary>
    /// Pads the specified value with spaces on both sides so it is centered within the specified width.
    /// </summary>
    /// <param name="value">The value to center.</param>
    /// <param name="width">The total width of the resulting string.</param>
    /// <returns>The centered value padded with spaces, or the original value if its length is greater than or equal to the specified width.</returns>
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