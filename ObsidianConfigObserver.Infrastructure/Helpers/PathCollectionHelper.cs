using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Scrutor;

namespace ObsidianConfigObserver.Infrastructure.Helpers;

[ServiceDescriptor(typeof(PathCollectionHelper), ServiceLifetime.Singleton)]
public class PathCollectionHelper(IConfiguration configuration)
{
    public string ConfigurationFilepath { get; } =
        configuration.GetValue<string>("PathCollection:ConfigurationFilepath") ??
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "obsidian",
            "obsidian.json");

    public string UserDesktopEntryFilepath { get; } =
        configuration.GetValue<string>("PathCollection:UserDesktopEntryFilepath") ??
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "applications",
            "obsidian.desktop");

    public string CommonDesktopEntryFilepath { get; } =
        configuration.GetValue<string>("PathCollection:CommonDesktopEntryFilepath") ??
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "applications",
            "obsidian.desktop");
}