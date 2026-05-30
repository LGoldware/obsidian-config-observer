using SlimMessageBus;

namespace ObsidianConfigObserver.Contracts.DesktopEntry.Commands;

public class UpdateUserDesktopEntryCommand : IRequest
{
    public required IEnumerable<Domain.Configuration.Vault> Vaults { get; init; }
}