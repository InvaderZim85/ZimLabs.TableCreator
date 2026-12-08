using System.Collections;
using System.Text;

using ZimLabs.TableCreator.Abstractions;
using ZimLabs.TableCreator.Enums;
using ZimLabs.TableCreator.Internal.Formatting;
using ZimLabs.TableCreator.Internal.Models;
using ZimLabs.TableCreator.Options.Lists;
using ZimLabs.TableCreator.Options.Table;

namespace ZimLabs.TableCreator.Internal.Sources;

/// <summary>
/// Builds list and table representations for a single object value by using property metadata.
/// </summary>
/// <param name="metadataProvider">
/// Provides metadata for the properties that should be included when building the value model.
/// </param>
/// <remarks>
/// Intended for internal use when converting object values into formatted value lists or table models.
/// </remarks>
internal sealed class ObjectValueModelBuilder(
    IPropertyMetadataProvider metadataProvider)
{
    /// <summary>
    /// Builds a formatted value list from the metadata-backed properties of the specified object.
    /// </summary>
    /// <typeparam name="T">The type of object whose property values are used to build the list.</typeparam>
    /// <param name="value">The object instance from which property values are read.</param>
    /// <param name="options">The list creation options that control property overrides, list style, and formatting behavior.</param>
    /// <returns>A formatted string containing the object's property values, or an empty string when no properties are available.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="value" /> or <paramref name="options" /> is null.</exception>
    public string BuildValueList<T>(
        T value,
        TableCreatorListOptions options)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(options);

        ThrowIfEnumerable<T>();

        var properties = metadataProvider.GetProperties<T>(options.Overrides);

        if (properties.Count == 0)
            return string.Empty;

        var maxNameLength = properties.Max(property => property.DisplayName.Length);

        var builder = new StringBuilder();

        var count = 1;
        foreach (var property in properties)
        {
            var indicator = options.ListType == ListType.Bullets
                ? "-"
                : $"{count++}.";

            var paddingLength = options.AlignProperties
                ? maxNameLength - property.DisplayName.Length
                : 0;

            var rawValue = property.GetValue(value);
            var formattedValue = ValueFormatter.Format(rawValue, property.Format, options.Culture);

            builder
                .Append(indicator)
                .Append(' ')
                .Append(property.DisplayName);
                
            // Add the alignment if specified
            if (options.AlignProperties)
                builder.Append('.', paddingLength);

            builder
                .Append(": ")
                .AppendLine(formattedValue);
        }

        return builder.ToString();
    }

    /// <summary>
    /// Builds a table model containing the metadata-backed property names and formatted values of the specified object.
    /// </summary>
    /// <typeparam name="T">The type of object whose property values are used to build the table.</typeparam>
    /// <param name="value">The object instance from which property values are read.</param>
    /// <param name="options">The table creation options that control property overrides and formatting behavior.</param>
    /// <returns>A table model with key and value columns containing one row for each available property.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="value" /> or <paramref name="options" /> is null.</exception>
    public TableModel BuildValueTable<T>(
        T value,
        TableCreatorOptions options)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(options);

        ThrowIfEnumerable<T>();

        var properties = metadataProvider.GetProperties<T>(options.Overrides);

        var columns = new[]
        {
            new TableColumn("Key", "Key", TextAlign.Left),
            new TableColumn("Value", "Value", TextAlign.Left)
        };

        var rows = properties
            .Select((property, index) =>
            {
                var rawValue = property.GetValue(value);
                var formattedValue = ValueFormatter.Format(rawValue, property.Format, options.Culture);

                IReadOnlyList<TableCell> cells =
                [
                    new("Key", property.DisplayName),
                    new("Value", formattedValue)
                ];

                return new TableRow(index + 1, cells);
            })
            .ToList();

        return new TableModel(columns, rows);
    }

    /// <summary>
    /// Throws an exception when the specified type represents an enumerable sequence other than a string.
    /// </summary>
    /// <typeparam name="T">The type to validate.</typeparam>
    /// <exception cref="NotSupportedException">Thrown when <typeparamref name="T" /> implements <see cref="IEnumerable" /> and is not <see cref="string" />.</exception>
    private static void ThrowIfEnumerable<T>()
    {
        if (typeof(IEnumerable).IsAssignableFrom(typeof(T)) && typeof(T) != typeof(string))
        {
            throw new NotSupportedException(
                "The specified type is not supported by this method. Please use CreateTable or SaveTable instead.");
        }
    }
}