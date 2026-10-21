using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Scrutor;

namespace ObsidianConfigObserver.Infrastructure.Helpers;

[ServiceDescriptor(typeof(PathCollectionHelper), ServiceLifetime.Singleton)]
public class PathCollectionHelper
{
    private const string DefaultDesktopEntryName = "md.obsidian.Obsidian.desktop";
    
    public string ConfigurationFilePath { get; }
    public string UserDesktopEntryFilePath { get; }
    public string CommonDesktopEntryFilePath { get; }

    public PathCollectionHelper(IConfiguration configuration)
    {
        var configPath = configuration.GetValue<string>("PathCollection:ConfigurationFilePath");
        if (!string.IsNullOrWhiteSpace(configPath))
        {
            ConfigurationFilePath = Path.IsPathRooted(configPath)
                ? configPath
                : Path.Combine(Directory.GetCurrentDirectory(),
                    configPath);
        }
        else
        {
            ConfigurationFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "obsidian", "obsidian.json");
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
                DefaultDesktopEntryName);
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
                DefaultDesktopEntryName);
        }
    }
}