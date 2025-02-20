using ObsidianConfigObserver.Desktop.Daemon.Services;

namespace ObsidianConfigObserver.Desktop.Daemon.Extensions;

public static class ServicesExtensions
{
    public static void AddDaemonLayer(this IServiceCollection services)
    {
        services.AddHostedService<ConfigFileWatcher>();
    }
}