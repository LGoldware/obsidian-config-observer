using ObsidianConfigWatcherService.Helpers;
using ObsidianConfigWatcherService.Helpers.Interfaces;
using ObsidianConfigWatcherService.Models;
using ObsidianConfigWatcherService.Providers;
using ObsidianConfigWatcherService.Providers.Interfaces;
using ObsidianConfigWatcherService.Services;

IHost host = Host.CreateDefaultBuilder(args)
    .UseSystemd()
    .ConfigureServices(services =>
    {
        services.AddTransient<IDesktopEntryActionsUpdater, LinuxDesktopEntryActionsUpdater>();
        services.AddTransient<IProvider<ObsidianConfigModel>, ObsidianConfigProvider>();
        
        services.AddSingleton<IConfigurationKeeper>(new ConfigurationKeeper());
        
        services.AddHostedService<ObsidianConfigWatcher>();
    })
    .Build();

await host.RunAsync();