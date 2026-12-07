using System.Reflection;

using ZimLabs.TableCreator.Abstractions;
using ZimLabs.TableCreator.Attributes;
using ZimLabs.TableCreator.Options;

namespace ZimLabs.TableCreator.Internal.Metadata;

/// <summary>
/// Provides metadata for public instance properties by inspecting types through reflection.
/// </summary>
/// <remarks>
/// This provider builds property metadata for table and value rendering operations, applying
/// configured override entries, excluding ignored properties, and ordering the resulting
/// metadata before it is consumed by model builders.
/// </remarks>
internal sealed class ReflectionPropertyMetadataProvider : IPropertyMetadataProvider
{
    /// <inheritdoc />
    public IReadOnlyList<PropertyMetadata> GetProperties<T>(IReadOnlyList<ColumnOverride> overrides)
    {
        ArgumentNullException.ThrowIfNull(overrides);

        return
        [
            .. typeof(T)
                .GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Select(property => CreateMetadata(property, overrides))
                .Where(metadata => !metadata.Ignore)
                .OrderBy(metadata => metadata.Order)
        ];
    }

    /// <summary>
    /// Creates metadata for the specified property by applying appearance settings from attributes or overrides.
    /// </summary>
    /// <param name="property">The property for which metadata is created.</param>
    /// <param name="overrides">The collection of appearance overrides used to customize the property metadata.</param>
    /// <returns>The metadata describing the specified property.</returns>
    private static PropertyMetadata CreateMetadata(
        PropertyInfo property,
        IReadOnlyList<ColumnOverride> overrides)
    {
        var columnOverride = GetOverride(property, overrides);
        var appearance = GetAppearance(property, columnOverride);
        var ignore = columnOverride?.Ignore ?? property.GetCustomAttribute<IgnorePropertyAttribute>() is not null;

        return new PropertyMetadata(
            Name: property.Name,
            DisplayName: string.IsNullOrWhiteSpace(appearance.DisplayName)
                ? property.Name
                : appearance.DisplayName,
            Format: appearance.Format,
            Ignore: ignore,
            TextAlign: appearance.TextAlign,
            Order: appearance.Order,
            GetValue: property.GetValue);
    }

    /// <summary>
    /// Gets the matching column override for the specified property.
    /// </summary>
    /// <param name="property">The property for which an override is resolved.</param>
    /// <param name="overrides">The available column overrides.</param>
    /// <returns>The matching override, or <see langword="null"/> when no override exists.</returns>
    private static ColumnOverride? GetOverride(
        PropertyInfo property,
        IReadOnlyList<ColumnOverride> overrides)
    {
        return overrides.FirstOrDefault(entry =>
            entry.SourceName.Equals(property.Name, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Gets the appearance metadata for the specified property, preferring a matching override entry over the property's attribute.
    /// </summary>
    /// <param name="property">The property whose appearance metadata is resolved.</param>
    /// <param name="overrideEntry">The matching column override, if one exists.</param>
    /// <returns>The resolved appearance metadata for the specified property.</returns>
    private static ColumnAppearance GetAppearance(
        PropertyInfo property,
        ColumnOverride? overrideEntry)
    {
        if (overrideEntry?.Appearance is not null)
            return overrideEntry.Appearance;

        var attribute = property.GetCustomAttribute<AppearanceAttribute>();
        return attribute is null
            ? new ColumnAppearance()
            : ToColumnAppearance(attribute);
    }

    /// <summary>
    /// Converts an appearance attribute into column appearance options.
    /// </summary>
    /// <param name="attribute">The appearance attribute containing display and formatting settings.</param>
    /// <returns>A column appearance instance populated from the specified attribute.</returns>
    private static ColumnAppearance ToColumnAppearance(AppearanceAttribute attribute)
    {
        return new ColumnAppearance(
            DisplayName: attribute.DisplayName,
            Format: attribute.Format,
            TextAlign: attribute.TextAlign,
            Order: attribute.Order);
    }
}