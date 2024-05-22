using ObsidianConfigWatcherService.Enums;
using ObsidianConfigWatcherService.Extensions;
using ObsidianConfigWatcherService.Helpers.Interfaces;
using ObsidianConfigWatcherService.Models;
using ObsidianConfigWatcherService.Providers;
using ObsidianConfigWatcherService.Providers.Interfaces;

namespace ObsidianConfigWatcherService.Services;

/// <summary>
/// Class that manages events related to changes to the Obsidian configuration file
/// </summary>
public class ObsidianConfigWatcher : BackgroundService
{
    private readonly ILogger<ObsidianConfigWatcher> _logger;
    private readonly IConfigurationKeeper _configurationKeeper;
    private readonly IDesktopEntryActionsUpdater _desktopEntryActionsUpdater;
    private readonly IProvider<ObsidianConfigModel> _obsidianConfigProvider;

    private readonly FileSystemWatcher _fsWatcher;

    public ObsidianConfigWatcher(ILogger<ObsidianConfigWatcher> logger, IConfigurationKeeper configurationKeeper,
        IDesktopEntryActionsUpdater desktopEntryActionsUpdater, IProvider<ObsidianConfigModel> obsidianConfigProvider)
    {
        _logger = logger;
        _configurationKeeper = configurationKeeper;
        _desktopEntryActionsUpdater = desktopEntryActionsUpdater;
        _obsidianConfigProvider = obsidianConfigProvider;

        _fsWatcher = new FileSystemWatcher();
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        SetupConfigurationKeeper();
        SetupFileWatcher();

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(200, stoppingToken);
        }
        await Task.CompletedTask;
    }

    private void SetupConfigurationKeeper()
    {
        var config = _obsidianConfigProvider.Load();

        if (config.ContainsOpenParamsIsTrue())
        {
            UpdateConfigFile(config);
            UpdateDesktopEntry(config);        
        }
        else
            _configurationKeeper.SetConfiguration(config);
    }
    private void SetupFileWatcher()
    {
        _fsWatcher.Path = ObsidianConfigProvider.ObsidianConfigDirectoryPath;
        _fsWatcher.Filter = ObsidianConfigProvider.FILENAME;
        
        _fsWatcher.NotifyFilter = NotifyFilters.LastWrite;
        _fsWatcher.IncludeSubdirectories = false;
        _fsWatcher.EnableRaisingEvents = true;
        
        _fsWatcher.Changed += ObsidianConfigChanged;
    }

    private void ObsidianConfigChanged(object sender, FileSystemEventArgs e)
    {
        _logger.LogInformation("Configuration file has been changed.");
        
        var newConfig = _obsidianConfigProvider.Load();
        var reason = _configurationKeeper.GetReasonToUpdate(newConfig);

        _logger.LogInformation($"Reason to update: {reason}.");
        
        switch (reason)
        {
            case ReasonToUpdate.ChangedCountOfVaults:
                UpdateConfigFile(newConfig);
                UpdateDesktopEntry(newConfig);
                break;
            case ReasonToUpdate.OpenPropertyExist:
                UpdateConfigFile(newConfig);
                break;
            case ReasonToUpdate.NoReason:
            default:
                break;
        }
    }

    private void UpdateDesktopEntry(ObsidianConfigModel newConfig)
    {
        _desktopEntryActionsUpdater.UpdateActions(newConfig);
        
        _logger.LogInformation("Desktop entry has been updated.");
    }
    private void UpdateConfigFile(ObsidianConfigModel newConfig)
    {
        newConfig.SetOpenParamToFalse();
        _configurationKeeper.SetConfiguration(newConfig);
        _obsidianConfigProvider.Save(newConfig);
        
        _logger.LogInformation("Configuration file has been updated.");
    }
}