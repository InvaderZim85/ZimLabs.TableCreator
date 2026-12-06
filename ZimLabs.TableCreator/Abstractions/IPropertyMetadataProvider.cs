using ZimLabs.TableCreator.Internal.Metadata;
using ZimLabs.TableCreator.Options;

namespace ZimLabs.TableCreator.Abstractions;

/// <summary>
/// Defines a provider that creates metadata for a type's properties for use during table and value model generation.
/// </summary>
/// <remarks>
/// Implementations inspect a target type and apply any supplied appearance overrides to determine how each property should be represented, including display information, ordering, formatting, alignment, visibility, and value access.
/// </remarks>
internal interface IPropertyMetadataProvider
{
    /// <summary>
    /// Gets metadata for the properties of the specified type, applying any supplied appearance overrides.
    /// </summary>
    /// <typeparam name="T">The type whose properties are inspected.</typeparam>
    /// <param name="overrides">The property appearance overrides to apply when creating the metadata.</param>
    /// <returns>A read-only list of property metadata for the specified type.</returns>
    IReadOnlyList<PropertyMetadata> GetProperties<T>(IReadOnlyList<ColumnOverride> overrides);
}