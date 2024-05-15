using ObsidianConfigWatcherService.Models;

namespace ObsidianConfigWatcherService.Helpers.Interfaces;

public interface IDesktopEntryActionsUpdater
{
    /// <summary>
    /// Updating desktop entry based on configuration
    /// </summary>
    /// <param name="config">Obsidian configuration</param>
    public void UpdateActions(ObsidianConfigModel config);
}