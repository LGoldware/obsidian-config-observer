using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Scrutor;

namespace ObsidianConfigObserver.Infrastructure.Helpers;

[ServiceDescriptor(typeof(PathCollectionHelper), ServiceLifetime.Singleton)]
public class PathCollectionHelper
{
    public string ConfigurationDirectory { get; }
    public string ConfigurationFilePath { get; }
    public string UserDesktopEntryFilePath { get; }
    public string CommonDesktopEntryFilePath { get; }

    public PathCollectionHelper(IConfiguration configuration)
    {
        var configFilePath = configuration.GetValue<string>("PathCollection:ConfigurationFilePath");
        if (!string.IsNullOrWhiteSpace(configFilePath))
        {
            if (Path.IsPathRooted(configFilePath))
            {
                ConfigurationFilePath = configFilePath;
                ConfigurationDirectory = Path.GetDirectoryName(configFilePath)!;
            }
            else
            {
                ConfigurationDirectory = Directory.GetCurrentDirectory();
                ConfigurationFilePath = Path.Combine(ConfigurationDirectory, configFilePath);
            }
        }
        else
        {
            ConfigurationDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                                         "obsidian");
            ConfigurationFilePath = Path.Combine(ConfigurationDirectory, "obsidian.json");
        }

        var userEntryPath = configuration.GetValue<string>("PathCollection:UserDesktopEntryFilePath");
        if (!string.IsNullOrWhiteSpace(userEntryPath))
        {
            UserDesktopEntryFilePath = Path.IsPathRooted(userEntryPath)
                ? userEntryPath
                : Path.Combine(Directory.GetCurrentDirectory(),
                    userEntryPath);
        }
        else
        {
            UserDesktopEntryFilePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "applications",
                "obsidian.desktop");
        }
        
        var commonEntryPath = configuration.GetValue<string>("PathCollection:CommonDesktopEntryFilePath");
        if (!string.IsNullOrWhiteSpace(commonEntryPath))
        {
            CommonDesktopEntryFilePath = Path.IsPathRooted(commonEntryPath)
                ? commonEntryPath
                : Path.Combine(Directory.GetCurrentDirectory(),
                    commonEntryPath);
        }
        else
        {
            CommonDesktopEntryFilePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                "applications",
                "obsidian.desktop");
        }
    }
}