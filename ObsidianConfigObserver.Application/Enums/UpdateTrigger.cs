namespace ObsidianConfigObserver.Application.Enums;

public enum UpdateTrigger
{
    ConfigurationMissing,
    VaultsCountChanged,
    TrackedPropertiesChanged,
    UntrackedPropertiesChanged,
    None,
}