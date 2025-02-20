using Microsoft.Extensions.Logging;
using ObsidianConfigObserver.Application.Data;
using ObsidianConfigObserver.Contracts.Configuration.Commands;
using ObsidianConfigObserver.Contracts.Configuration.Events;
using ObsidianConfigObserver.Contracts.Configuration.Queries;
using SlimMessageBus;

namespace ObsidianConfigObserver.Application.Configuration.Handler;

internal class ConfigurationEventsHandler(
    IMessageBus messageBus,
    ILogger<ConfigurationEventsHandler> logger,
    IDesktopEntryUpdaterService desktopEntryService) : IConsumer<ConfigurationUpdatedEvent>
{
    public async Task OnHandle(ConfigurationUpdatedEvent notification, CancellationToken cancellationToken)
    {
        var currentConfig = await messageBus.Send(new GetCurrentConfigurationQuery(), cancellationToken: cancellationToken).ConfigureAwait(false);
        var newConfig = await messageBus.Send(new GetNewConfigurationQuery(), cancellationToken: cancellationToken).ConfigureAwait(false);
        
        var reason = GetReason(currentConfig, newConfig);
        logger.LogInformation("Update reason is {reason}", reason);

        switch (reason)
        {
            case UpdateReason.CurrentConfigurationNotSet:
            case UpdateReason.ChangedCountOfVaults:
            {
                NormalizeNewConfiguration();
                await UpdateConfiguration();
                await UpdateDesktopEntry();
                break;
            }
            case UpdateReason.OpenPropertyExists:
            {
                NormalizeNewConfiguration();
                await UpdateConfiguration();
                break;
            }
            case UpdateReason.ChangedNotObservableProperties:
            case UpdateReason.NoReason:
            default:
            {
                break;
            }
        }

        return;
        
        void NormalizeNewConfiguration()
        {
            newConfig.Vaults.AsParallel().ForAll(x => x.Open = false);
        }
        async Task UpdateConfiguration()
        {
            UpdateConfigurationCommand updateConfigCommand = new () { Configuration = newConfig };
            await messageBus.Send(updateConfigCommand, cancellationToken: cancellationToken).ConfigureAwait(false);
        }
        async Task UpdateDesktopEntry()
        {
            await desktopEntryService.UpdateAsync(newConfig.Vaults).ConfigureAwait(false);
        }
    }
    
    private UpdateReason GetReason(Domain.Configuration.Configuration? current, Domain.Configuration.Configuration? loaded)
    {
        if(current is null)
        {
            return UpdateReason.CurrentConfigurationNotSet;
        }
            
        if (current.Equals(loaded))
        {
            return UpdateReason.NoReason;
        }

        if (current.Vaults.Count() != loaded!.Vaults.Count())
        {
            return UpdateReason.ChangedCountOfVaults;
        }
        
        if(loaded.Vaults.Any(x => x.Open))
        {
            return UpdateReason.OpenPropertyExists;
        }

        return UpdateReason.ChangedNotObservableProperties;
    }
    
    private enum UpdateReason
    {
        CurrentConfigurationNotSet,
        ChangedCountOfVaults,
        OpenPropertyExists,
        ChangedNotObservableProperties,
        NoReason,
    }
}