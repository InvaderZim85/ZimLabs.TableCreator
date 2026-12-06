using System.Text;

using ZimLabs.TableCreator.Abstractions;
using ZimLabs.TableCreator.Internal.Formatting;
using ZimLabs.TableCreator.Internal.Models;
using ZimLabs.TableCreator.Options;

namespace ZimLabs.TableCreator.Internal.Rendering;

internal sealed class CsvTableRenderer : ITableRenderer
{
    public string Render(TableModel table, TableCreatorOptions options)
    {
        ArgumentNullException.ThrowIfNull(table);
        ArgumentNullException.ThrowIfNull(options);

        if (table.Rows.Count == 0 && !options.AddHeader)
            return string.Empty;

        var builder = new StringBuilder();

        if (options.AddHeader)
        {
            var headers = table.Columns
                .Select(column => CsvEscaper.Escape(column.DisplayName, options.Delimiter))
                .ToList();

            if (options.PrintLineNumbers)
                headers.Insert(0, "Row");

            builder.AppendLine(string.Join(options.Delimiter, headers));
        }

        foreach (var row in table.Rows)
        {
            var values = row.Cells
                .Select(cell => CsvEscaper.Escape(cell.Value, options.Delimiter))
                .ToList();

            if (options.PrintLineNumbers)
                values.Insert(0, row.Number.ToString());

            builder.AppendLine(string.Join(options.Delimiter, values));
        }

        return builder.ToString();
    }
}