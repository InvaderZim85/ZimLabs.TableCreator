using System.Globalization;
using System.Text;

using ZimLabs.TableCreator.Enums;

namespace ZimLabs.TableCreator.Options.Lists;

/// <summary>
/// Specifies configuration settings for generating a value list from an object.
/// </summary>
/// <remarks>
/// Determines the list marker style, property-name alignment behavior, text encoding, culture-specific formatting, and appearance overrides applied during value-list generation.
/// </remarks>
public sealed record TableCreatorListOptions
{
    /// <summary>
    /// Creates a builder configured to generate bullet lists.
    /// </summary>
    /// <returns>A builder initialized with the default bullet-list options.</returns>
    public static BulletTableCreatorListOptionsBuilder ForBullet() => new();

    /// <summary>
    /// Creates a builder configured to generate numbered lists.
    /// </summary>
    /// <returns>A builder initialized with the default numbered-list options.</returns>
    public static NumberTableCreatorListOptionsBuilder ForNumber() => new();

    /// <summary>
    /// Creates a bullet-list builder initialized with this options instance.
    /// </summary>
    /// <returns>A bullet-list builder initialized with these options.</returns>
    public BulletTableCreatorListOptionsBuilder ToBulletBuilder() => new(this);

    /// <summary>
    /// Creates a numbered-list builder initialized with this options instance.
    /// </summary>
    /// <returns>A numbered-list builder initialized with these options.</returns>
    public NumberTableCreatorListOptionsBuilder ToNumberBuilder() => new(this);
    
    /// <summary>
    /// Gets the predefined options for generating bullet lists.
    /// </summary>
    /// <value>Options configured to use <see cref="Enums.ListType.Bullets"/>.</value>
    public static TableCreatorListOptions Bullets { get; } = new()
    {
        ListType = ListType.Bullets
    };

    
    /// <summary>
    /// Gets the predefined options for generating numbered lists.
    /// </summary>
    /// <value>Options configured to use <see cref="ListType.Numbers"/>.</value>
    public static TableCreatorListOptions Numbers { get; } = new()
    {
        ListType = ListType.Numbers
    };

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