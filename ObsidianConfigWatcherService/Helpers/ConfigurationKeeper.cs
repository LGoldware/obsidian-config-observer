using ObsidianConfigWatcherService.Enums;
using ObsidianConfigWatcherService.Extensions;
using ObsidianConfigWatcherService.Helpers.Interfaces;
using ObsidianConfigWatcherService.Models;

namespace ObsidianConfigWatcherService.Helpers;

internal class ConfigurationKeeper : IConfigurationKeeper
{
    private ObsidianConfigModel _currentConfiguration;
    
    public ReasonToUpdate GetReasonToUpdate(ObsidianConfigModel newConfiguration)
    {
        if (_currentConfiguration.DeepCompareToEquals(newConfiguration))
            return ReasonToUpdate.NoReason;

        if (_currentConfiguration.CountSpaces()!= newConfiguration.CountSpaces())
            return ReasonToUpdate.ChangedCountOfVaults;
        
        if(newConfiguration.ContainsOpenParamsIsTrue())
            return ReasonToUpdate.OpenPropertyExist;

        return ReasonToUpdate.NoReason;
    }
    
    public void SetConfiguration(ObsidianConfigModel newConfiguration)
    {
        _currentConfiguration = newConfiguration;
    }
}