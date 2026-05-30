using Microsoft.Extensions.Logging;
using ObsidianConfigObserver.Application.Configuration.Extensions;
using ObsidianConfigObserver.Application.Enums;
using ObsidianConfigObserver.Application.Extensions;
using ObsidianConfigObserver.Contracts.Configuration.Commands;
using ObsidianConfigObserver.Contracts.Configuration.Events;
using ObsidianConfigObserver.Contracts.Configuration.Queries;
using ObsidianConfigObserver.Contracts.DesktopEntry.Commands;
using ObsidianConfigObserver.Domain.Configuration;
using SlimMessageBus;

namespace ObsidianConfigObserver.Application.Configuration.Handlers;

internal class ConfigurationEventsHandler(
    IMessageBus messageBus,
    ILogger<ConfigurationEventsHandler> logger) 
    : IConsumer<ConfigurationUpdatedEvent>
{
    public async Task OnHandle(ConfigurationUpdatedEvent notification, CancellationToken cancellationToken)
    {
        var current = await messageBus
            .Send(new GetCurrentConfigurationQuery(), cancellationToken: cancellationToken)
            .ConfigureAwait(false);
        var loaded = await messageBus
            .Send(new GetNewConfigurationQuery(), cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        var trigger = current.GetTriggerToUpdate(loaded);
        logger.LogInformation("Update trigger is {trigger}", trigger);

        switch (trigger)
        {
            case UpdateTrigger.ConfigurationMissing:
            case UpdateTrigger.VaultsCountChanged:
                await ApplyConfiguration(loaded, cancellationToken);
                await UpdateDesktopEntry(loaded.Vaults, cancellationToken);
                break;
            case UpdateTrigger.TrackedPropertiesChanged:
                await ApplyConfiguration(loaded, cancellationToken);
                break;
            case UpdateTrigger.UntrackedPropertiesChanged:
            case UpdateTrigger.None:
            default:
                break;
        }
    }

    private async Task ApplyConfiguration(Domain.Configuration.Configuration config,
        CancellationToken cancellationToken)
    {
        config.Vaults.AsParallel().ForAll(x => x.Open = false);

        UpdateConfigurationCommand updateConfigCommand = new () { Configuration = config };
        await messageBus.Send(updateConfigCommand, cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    private async Task UpdateDesktopEntry(IEnumerable<Vault> vaults, CancellationToken cancellationToken)
    {
        UpdateUserDesktopEntryCommand command = new() { Vaults = vaults };
        await messageBus.Send(command, cancellationToken: cancellationToken).ConfigureAwait(false);
    }
}