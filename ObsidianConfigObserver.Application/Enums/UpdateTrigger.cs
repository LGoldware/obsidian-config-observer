namespace ObsidianConfigObserver.Application.Enums;

internal enum UpdateTrigger
{
    ConfigurationMissing,
    VaultsCountChanged,
    TrackedPropertiesChanged,
    UntrackedPropertiesChanged,
    None,
}