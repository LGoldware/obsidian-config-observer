using ObsidianConfigWatcherService.Enums;
using ObsidianConfigWatcherService.Models;

namespace ObsidianConfigWatcherService.Helpers.Interfaces;

public interface IConfigurationKeeper
{
    /// <summary>
    /// Get reason to update, based on difference on last actual configuration and new configuration
    /// </summary>
    /// <param name="newConfiguration">New Obsidian configuration</param>
    /// <returns>Reason why need do some actions to update</returns>
    public ReasonToUpdate GetReasonToUpdate(ObsidianConfigModel newConfiguration);
    
    /// <summary>
    /// Setting new actual configuration
    /// </summary>
    /// <param name="newConfiguration">New Obsidian configuration</param>
    public void SetConfiguration(ObsidianConfigModel newConfiguration);
}