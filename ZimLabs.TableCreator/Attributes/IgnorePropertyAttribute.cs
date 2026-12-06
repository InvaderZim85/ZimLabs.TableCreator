namespace ZimLabs.TableCreator.Attributes;

/// <summary>
/// Marks a property to be excluded from table creation or related property processing.
/// </summary>
/// <remarks>
/// Apply this attribute to properties that should not be included when generating table columns,
/// mapping property values, or inspecting a model for tabular output.
/// </remarks>
[AttributeUsage(AttributeTargets.Property)]
public sealed class IgnorePropertyAttribute : Attribute;