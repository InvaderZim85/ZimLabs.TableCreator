using System.Globalization;
using System.Text;

using ZimLabs.TableCreator.Enums;

namespace ZimLabs.TableCreator.Options;

/// <summary>
/// Specifies configuration settings for generating a value list from an object.
/// </summary>
/// <remarks>
/// Determines the list marker style, property-name alignment behavior, text encoding, culture-specific formatting, and appearance overrides applied during value-list generation.
/// </remarks>
public sealed record TableCreatorListOptions
{
    /// <summary>
    /// Gets the default options used when creating value list output.
    /// </summary>
    /// <remarks>
    /// Provides a shared default configuration for list creation operations when no custom options are specified.
    /// </remarks>
    public static TableCreatorListOptions Default { get; } = new();

    /// <summary>
    /// Gets the style used for list item indicators in the generated list output.
    /// </summary>
    /// <remarks>
    /// Defaults to <see cref="ListType.Bullets" />.
    /// </remarks>
    public ListType ListType { get; init; } = ListType.Bullets;

    /// <summary>
    /// Gets a value indicating whether property names are padded to align value separators in the generated list output.
    /// </summary>
    /// <remarks>
    /// Defaults to true.
    /// </remarks>
    public bool AlignProperties { get; init; } = true;

    /// <summary>
    /// Gets the text encoding used when writing the generated list output to a file.
    /// </summary>
    /// <remarks>
    /// Defaults to UTF-8.
    /// </remarks>
    public Encoding Encoding { get; init; } = Encoding.UTF8;

    /// <summary>
    /// Gets the culture used when formatting values in the generated list output.
    /// </summary>
    /// <remarks>
    /// The culture affects culture-sensitive conversions such as date, time, number, and currency formatting. Defaults to the current culture.
    /// </remarks>
    public CultureInfo Culture { get; init; } = CultureInfo.CurrentCulture;

    /// <summary>
    /// Gets the collection of appearance overrides applied to properties when building the list output.
    /// </summary>
    /// <remarks>
    /// Each entry identifies a target property by name and supplies the appearance settings that should be used instead of the property's declared metadata.
    /// </remarks>
    public IReadOnlyList<ColumnOverride> Overrides { get; init; } = [];
}