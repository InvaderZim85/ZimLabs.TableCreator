using ZimLabs.TableCreator.Enums;

namespace ZimLabs.TableCreator.Options;

/// <summary>
/// Builds table creator options for Markdown output.
/// </summary>
public sealed class MarkdownTableCreatorOptionsBuilder : TableCreatorOptionsBuilder<MarkdownTableCreatorOptionsBuilder>
{
    /// <inheritdoc/>
    internal MarkdownTableCreatorOptionsBuilder() : base(TableCreatorOptions.Markdown) { }
    
    /// <summary>
    /// Builds options for creating tables with the default output format.
    /// </summary>
    internal MarkdownTableCreatorOptionsBuilder(TableCreatorOptions options) : base(options with
    {
        OutputType = OutputType.Markdown
    }) { }
}