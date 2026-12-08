using ZimLabs.TableCreator.Enums;

namespace ZimLabs.TableCreator.Options.Table;

/// <summary>
/// Builds table creator options for Markdown output.
/// </summary>
public sealed class MarkdownTableCreatorOptionsBuilder : TableCreatorOptionsBuilder<MarkdownTableCreatorOptionsBuilder>
{
    /// <inheritdoc/>
    internal MarkdownTableCreatorOptionsBuilder() : base(TableCreatorOptions.Markdown) { }
    
    /// <summary>
    /// Initializes a new Markdown-output builder from the specified options.
    /// </summary>
    /// <param name="options">The table creator options to initialize the builder from.</param>
    internal MarkdownTableCreatorOptionsBuilder(TableCreatorOptions options) : base(options with
    {
        OutputType = OutputType.Markdown
    }) { }
}