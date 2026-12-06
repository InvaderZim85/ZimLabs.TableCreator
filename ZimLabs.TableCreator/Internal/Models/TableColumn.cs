using ZimLabs.TableCreator.Enums;

namespace ZimLabs.TableCreator.Internal.Models;

internal sealed record TableColumn(
    string Name,
    string DisplayName,
    TextAlign Align);