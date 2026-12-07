using ZimLabs.TableCreator.Enums;

namespace ZimLabs.TableCreator.Options;

/// <summary>
/// Builds table creator options for the default table output.
/// </summary>
public sealed class DefaultTableCreatorOptionsBuilder : TableCreatorOptionsBuilder<DefaultTableCreatorOptionsBuilder>
{
    /// <inheritdoc/>
    internal DefaultTableCreatorOptionsBuilder() : base(TableCreatorOptions.Default) { }

    /// <summary>
    /// Builds options for creating tables with the default output format.
    /// </summary>
    internal DefaultTableCreatorOptionsBuilder(TableCreatorOptions options) : base(options with
    {
        OutputType = OutputType.Default
    }) { }
}