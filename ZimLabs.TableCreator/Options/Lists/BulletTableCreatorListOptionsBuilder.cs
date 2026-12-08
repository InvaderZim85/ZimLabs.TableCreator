using ZimLabs.TableCreator.Enums;

namespace ZimLabs.TableCreator.Options.Lists;

/// <summary>
/// Builds list creation options that use bullet markers.
/// </summary>
public sealed class BulletTableCreatorListOptionsBuilder : TableCreatorListOptionsBuilder<BulletTableCreatorListOptionsBuilder>
{
    /// <summary>
    /// Initializes a new instance configured with the predefined bullet-list options.
    /// </summary>
    internal BulletTableCreatorListOptionsBuilder() : base(TableCreatorListOptions.Bullets) { }
    
    
    /// <summary>
    /// Initializes a new instance from the specified options and configures it to use bullet markers.
    /// </summary>
    /// <param name="options">The options to initialize the builder from.</param>
    internal BulletTableCreatorListOptionsBuilder(TableCreatorListOptions options) : base(options with
    {
        ListType = ListType.Bullets
    }){ }
}