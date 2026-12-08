using ZimLabs.TableCreator.Enums;

namespace ZimLabs.TableCreator.Internal.Models;

/// <summary>
/// Defines a column in the internal table model.
/// </summary>
/// <param name="Name">The source name used to associate cells with the column.</param>
/// <param name="DisplayName">The label displayed for the column.</param>
/// <param name="Align">The text alignment applied to values in the column.</param>
internal sealed record TableColumn(
    string Name,
    string DisplayName,
    TextAlign Align);