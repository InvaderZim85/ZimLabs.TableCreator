using ZimLabs.TableCreator.Enums;

namespace ZimLabs.TableCreator.Options.Lists;

/// <summary>
/// Builds list creation options that use numbered markers.
/// </summary>
public sealed class NumberTableCreatorListOptionsBuilder : TableCreatorListOptionsBuilder<NumberTableCreatorListOptionsBuilder>
{
    /// <summary>
    /// Initializes a new instance configured with the predefined numbered-list options.
    /// </summary>
    internal NumberTableCreatorListOptionsBuilder() : base(TableCreatorListOptions.Numbers) { }
    
    
    /// <summary>
    /// Initializes a new instance from the specified options and configures it to use numbered markers.
    /// </summary>
    /// <param name="options">The options to initialize the builder from.</param>
    internal NumberTableCreatorListOptionsBuilder(TableCreatorListOptions options) : base(options with
    {
        ListType = ListType.Numbers
    }){ }
}