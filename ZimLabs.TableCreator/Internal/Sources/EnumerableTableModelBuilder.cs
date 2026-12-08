using System.Globalization;

using ZimLabs.TableCreator.Abstractions;
using ZimLabs.TableCreator.Internal.Formatting;
using ZimLabs.TableCreator.Internal.Metadata;
using ZimLabs.TableCreator.Internal.Models;
using ZimLabs.TableCreator.Options.Table;

namespace ZimLabs.TableCreator.Internal.Sources;

/// <summary>
/// Builds table models from enumerable data sources by using property metadata to define columns and extract row values.
/// </summary>
/// <param name="metadataProvider">
/// The provider used to resolve property metadata, including display names, alignment, ordering, visibility, and value access.
/// </param>
/// <remarks>
/// This builder converts a sequence of reference-type items into a structured table model. It creates columns from the metadata of the source type and creates rows from the non-null items in the source sequence.
/// </remarks>
internal sealed class EnumerableTableModelBuilder(IPropertyMetadataProvider metadataProvider)
{
    /// <summary>
    /// Builds a table model from the specified enumerable source using the supplied table creation options.
    /// </summary>
    /// <typeparam name="T">The type of items in the source collection.</typeparam>
    /// <param name="source">The sequence of items used to create the table rows.</param>
    /// <param name="options">The options that define metadata overrides and table creation behavior.</param>
    /// <returns>A table model containing columns generated from item metadata and rows generated from the source items.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="source"/> or <paramref name="options"/> is <see langword="null"/>.</exception>
    public TableModel Build<T>(
        IEnumerable<T> source,
        TableCreatorOptions options)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(options);

        var properties = metadataProvider.GetProperties<T>(options.Overrides);

        var columns = properties
            .Select(property => new TableColumn(
                property.Name,
                property.DisplayName,
                property.TextAlign))
            .ToList();

        var rows = source
            .Select((item, index) => CreateRow(item, index + 1, properties, options.Culture))
            .ToList();

        return new TableModel(columns, rows);
    }

    /// <summary>
    /// Creates a table row for the specified item by formatting values from the provided property metadata.
    /// </summary>
    /// <typeparam name="T">The type of item used to create the row.</typeparam>
    /// <param name="item">The item whose property values are used to create the row cells.</param>
    /// <param name="rowNumber">The number assigned to the created row.</param>
    /// <param name="properties">The metadata that defines which values are extracted and how each cell is created.</param>
    /// <param name="culture">The culture used when formatting cell values.</param>
    /// <returns>A table row containing the formatted cells for the specified item.</returns>
    private static TableRow CreateRow<T>(
        T item,
        int rowNumber,
        IReadOnlyList<PropertyMetadata> properties,
        CultureInfo culture)
        where T : class
    {
        var cells = properties
            .Select(property =>
            {
                var rawValue = property.GetValue(item);
                var value = ValueFormatter.Format(rawValue, property.Format, culture);

                return new TableCell(property.Name, value);
            })
            .ToList();

        return new TableRow(rowNumber, cells);
    }
}