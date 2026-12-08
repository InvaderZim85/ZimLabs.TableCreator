using System.Data;
using System.Globalization;

using ZimLabs.TableCreator.Internal.Formatting;
using ZimLabs.TableCreator.Internal.Models;
using ZimLabs.TableCreator.Options;
using ZimLabs.TableCreator.Options.Table;

namespace ZimLabs.TableCreator.Internal.Sources;

/// <summary>
/// Provides functionality for converting a <see cref="System.Data.DataTable"/> into an internal table model using the specified table creation options.
/// </summary>
internal static class DataTableModelBuilder
{
    /// <summary>
    /// Builds a table model from the specified data table, applying column overrides, filtering ignored columns, ordering columns, and creating rows.
    /// </summary>
    /// <param name="table">The data table used to build the table model.</param>
    /// <param name="options">The table creation options that provide column overrides and formatting settings.</param>
    /// <returns>A table model containing the resolved columns and rows from the data table.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="table"/> or <paramref name="options"/> is null.</exception>
    public static TableModel Build(DataTable table, TableCreatorOptions options)
    {
        ArgumentNullException.ThrowIfNull(table);
        ArgumentNullException.ThrowIfNull(options);

        var columns = table.Columns
            .Cast<DataColumn>()
            .Select(column => CreateColumn(column, options.Overrides))
            .Where(entry => !entry.Ignore)
            .OrderBy(entry => entry.Order)
            .ToList();

        var tableColumns = columns
            .Select(entry => new TableColumn(
                entry.Name,
                entry.DisplayName,
                entry.Appearance.TextAlign))
            .ToList();

        var rows = table.Rows
            .Cast<DataRow>()
            .Select((row, index) => CreateRow(row, index + 1, columns, options.Culture))
            .ToList();

        return new TableModel(tableColumns, rows);
    }

    /// <summary>
    /// Creates a column entry for the specified data column, applying any matching appearance override.
    /// </summary>
    /// <param name="column">The data column used to create the column entry.</param>
    /// <param name="overrides">The appearance overrides used to customize the column entry.</param>
    /// <returns>A column entry containing the resolved name, display name, appearance, ignore flag, and order.</returns>
    private static DataTableColumnEntry CreateColumn(
        DataColumn column,
        IReadOnlyList<ColumnOverride> overrides)
    {
        var columnOverride = overrides.FirstOrDefault(entry => entry.SourceName.Equals(column.ColumnName, StringComparison.OrdinalIgnoreCase));
        var appearance = columnOverride?.Appearance ?? new ColumnAppearance();

        var displayName = string.IsNullOrWhiteSpace(appearance.DisplayName)
            ? column.ColumnName
            : appearance.DisplayName;

        return new DataTableColumnEntry(
            column.ColumnName,
            displayName,
            appearance,
            columnOverride?.Ignore ?? false,
            appearance.Order);
    }

    /// <summary>
    /// Creates a table row from the specified data row by formatting values for the provided columns using the specified culture.
    /// </summary>
    /// <param name="row">The data row that contains the source values for the table row.</param>
    /// <param name="rowNumber">The one-based row number to assign to the created table row.</param>
    /// <param name="columns">The column entries that define which values to read and how they should be formatted.</param>
    /// <param name="culture">The culture used when formatting cell values.</param>
    /// <returns>A table row containing formatted cells for the specified columns.</returns>
    private static TableRow CreateRow(
        DataRow row,
        int rowNumber,
        IReadOnlyList<DataTableColumnEntry> columns,
        CultureInfo culture)
    {
        var cells = columns
            .Select(column =>
            {
                var rawValue = row[column.Name];
                var value = ValueFormatter.Format(rawValue, column.Appearance.Format, culture);

                return new TableCell(column.Name, value);
            })
            .ToList();

        return new TableRow(rowNumber, cells);
    }

    /// <summary>
    /// Represents metadata for a column from a <see cref="System.Data.DataTable"/> that is used when building a table model.
    /// </summary>
    /// <param name="Name">The original column name in the source data table.</param>
    /// <param name="DisplayName">The column name to display in the generated table.</param>
    /// <param name="Appearance">The appearance settings applied to the column.</param>
    /// <param name="Ignore">A value indicating whether the column should be excluded from the generated table.</param>
    /// <param name="Order">The sort order used to position the column in the generated table.</param>
    private sealed record DataTableColumnEntry(
        string Name,
        string DisplayName,
        ColumnAppearance Appearance,
        bool Ignore,
        int Order);
}