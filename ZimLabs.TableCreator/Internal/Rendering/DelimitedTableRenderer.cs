using System.Text;

using ZimLabs.TableCreator.Abstractions;
using ZimLabs.TableCreator.Internal.Formatting;
using ZimLabs.TableCreator.Internal.Models;
using ZimLabs.TableCreator.Options.Table;

namespace ZimLabs.TableCreator.Internal.Rendering;

/// <summary>
/// Renders table models as delimiter-separated text for CSV output.
/// </summary>
/// <remarks>
/// Used by the table rendering infrastructure when delimiter-based output is requested. The renderer formats column headers and row values according to the supplied table creation options, including header output, line numbering, and delimiter handling.
/// </remarks>
internal sealed class DelimitedTableRenderer : ITableRenderer
{
    /// <summary>
    /// Renders the specified table model as delimited text using the provided table creation options.
    /// </summary>
    /// <param name="table">The table model containing the columns and rows to render.</param>
    /// <param name="options">The options that control delimiter handling, header output, quoting, and row number rendering.</param>
    /// <returns>The rendered delimited text representation of the table.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="table"/> or <paramref name="options"/> is <c>null</c>.</exception>
    public string Render(TableModel table, TableCreatorOptions options)
    {
        ArgumentNullException.ThrowIfNull(table);
        ArgumentNullException.ThrowIfNull(options);

        if (table.Rows.Count == 0 && !options.IncludeCsvHeader)
            return string.Empty;

        var builder = new StringBuilder();

        if (options.IncludeCsvHeader)
        {
            var headers = table.Columns
                .Select(column => DelimitedTextEscaper.Escape(column.DisplayName, options.Delimiter, options.AlwaysQuoteCsvText))
                .ToList();

            if (options.PrintRowNumbers)
                headers.Insert(0, options.RowNumbersColumnName);

            builder.AppendLine(string.Join(options.Delimiter, headers));
        }

        foreach (var row in table.Rows)
        {
            var values = row.Cells
                .Select(cell => DelimitedTextEscaper.Escape(cell.Value, options.Delimiter, options.AlwaysQuoteCsvText))
                .ToList();

            if (options.PrintRowNumbers)
                values.Insert(0, row.Number.ToString());

            builder.AppendLine(string.Join(options.Delimiter, values));
        }

        return builder.ToString();
    }
}