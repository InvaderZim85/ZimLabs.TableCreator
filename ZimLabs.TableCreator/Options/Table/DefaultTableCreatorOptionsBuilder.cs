using ZimLabs.TableCreator.Enums;

namespace ZimLabs.TableCreator.Options.Table;

/// <summary>
/// Builds table creator options for the default table output.
/// </summary>
public sealed class DefaultTableCreatorOptionsBuilder : TableCreatorOptionsBuilder<DefaultTableCreatorOptionsBuilder>
{
    /// <inheritdoc/>
    internal DefaultTableCreatorOptionsBuilder() : base(TableCreatorOptions.Default) { }

    /// <summary>
    /// Initializes a new default-output builder from the specified options.
    /// </summary>
    /// <param name="options">The table creator options to initialize the builder from.</param>
    internal DefaultTableCreatorOptionsBuilder(TableCreatorOptions options) : base(options with
    {
        OutputType = OutputType.Default
    }) { }
}