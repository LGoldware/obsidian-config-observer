using ObsidianConfigObserver.Application.Enums;

namespace ObsidianConfigObserver.Application.Configuration.Extensions;

internal static class ConfigurationExtensions
{
    public static UpdateTrigger GetTriggerToUpdate(this Domain.Configuration.Configuration? current,
        Domain.Configuration.Configuration? loaded)
    {
        if (current is null)
        {
            return UpdateTrigger.ConfigurationMissing;
        }

        if (current.Equals(loaded))
        {
            return UpdateTrigger.None;
        }

        if (current.Vaults.Count() != loaded!.Vaults.Count())
        {
            return UpdateTrigger.VaultsCountChanged;
        }

        if (loaded.Vaults.Any(x => x.Open))
        {
            return UpdateTrigger.TrackedPropertiesChanged;
        }

        return UpdateTrigger.UntrackedPropertiesChanged;
    }
}