using System.Text;

using ZimLabs.TableCreator.Abstractions;
using ZimLabs.TableCreator.Enums;
using ZimLabs.TableCreator.Internal.Models;
using ZimLabs.TableCreator.Options.Table;

namespace ZimLabs.TableCreator.Internal.Rendering;

/// <summary>
/// Renders table models as Markdown-formatted tables.
/// </summary>
/// <remarks>
/// Converts table column definitions and row data into a Markdown table representation,
/// including a header row, separator row, and data rows. Rendering behavior is controlled
/// by the supplied table creation options, such as whether line numbers are included.
/// </remarks>
internal sealed class MarkdownTableRenderer : ITableRenderer
{
    /// <summary>
    /// Renders the specified table model as a Markdown-formatted table using the provided rendering options.
    /// </summary>
    /// <param name="table">The table model containing the columns and rows to render.</param>
    /// <param name="options">The options that control rendering behavior, including whether line numbers are included.</param>
    /// <returns>A Markdown-formatted string representing the table.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="table"/> or <paramref name="options"/> is null.</exception>
    public string Render(TableModel table, TableCreatorOptions options)
    {
        ArgumentNullException.ThrowIfNull(table);
        ArgumentNullException.ThrowIfNull(options);

        var widths = ColumnWidthCalculator.Calculate(table);
        var rowNumberWidth = GetRowNumberWidth(table, options.RowNumbersColumnName);

        var builder = new StringBuilder();

        builder.AppendLine(RenderHeader(widths, options.PrintRowNumbers, options.RowNumbersColumnName, rowNumberWidth));
        builder.AppendLine(RenderSeparator(widths, options.PrintRowNumbers, rowNumberWidth));

        foreach (var row in table.Rows)
            builder.AppendLine(RenderRow(row, widths, options.PrintRowNumbers, rowNumberWidth));

        return builder.ToString();
    }

    /// <summary>
    /// Calculates the display width required for the row number column.
    /// </summary>
    /// <param name="table">The table model containing the rows whose numbers are evaluated.</param>
    /// <param name="rowHeaderName">The header text used for the row number column.</param>
    /// <returns>The greater of the row header text length and the character length of the largest row number, using zero when the table contains no rows.</returns>
    private static int GetRowNumberWidth(TableModel table, string rowHeaderName)
    {
        var maxRowNumber = table.Rows.Count == 0
            ? 0
            : table.Rows.Max(row => row.Number);

        return Math.Max(rowHeaderName.Length, maxRowNumber.ToString().Length);
    }

    /// <summary>
    /// Creates the Markdown header row for the specified column widths and optional line-number column.
    /// </summary>
    /// <param name="widths">The column width definitions that provide the display names and padding widths for the table columns.</param>
    /// <param name="printLineNumbers">A value indicating whether a leading line-number header column should be included.</param>
    /// <param name="rowHeaderName">The header text to use for the line-number column when line numbers are printed.</param>
    /// <param name="rowNumberWidth">The padding width to apply to the line-number header column.</param>
    /// <returns>A Markdown-formatted table header row.</returns>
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
    /// Renders the Markdown separator row using the specified column widths and optional line number formatting.
    /// </summary>
    /// <param name="widths">The column width definitions used to determine separator lengths and alignment markers.</param>
    /// <param name="printLineNumbers">A value indicating whether a separator column for row numbers should be included.</param>
    /// <param name="rowNumberWidth">The width used to align the row number separator when line numbers are printed.</param>
    /// <returns>A Markdown-formatted table separator row.</returns>
    private static string RenderSeparator(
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

    /// <summary>
    /// Renders a Markdown table row using the specified column widths and optional line number formatting.
    /// </summary>
    /// <param name="row">The table row containing the row number and cell values to render.</param>
    /// <param name="widths">The column width definitions used to align each cell value.</param>
    /// <param name="printLineNumbers">A value indicating whether the row number should be included in the rendered output.</param>
    /// <param name="rowNumberWidth">The width used to align the row number when line numbers are printed.</param>
    /// <returns>A Markdown-formatted table row.</returns>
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
                .Append(cellValue.PadRight(width.Width))
                .Append(" |");
        }

        return builder.ToString();
    }

    /// <summary>
    /// Creates a Markdown table separator segment for a column using the specified width and text alignment.
    /// </summary>
    /// <param name="width">The width of the column separator segment.</param>
    /// <param name="align">The text alignment used to determine the Markdown separator format.</param>
    /// <returns>A Markdown separator segment representing the specified column alignment.</returns>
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