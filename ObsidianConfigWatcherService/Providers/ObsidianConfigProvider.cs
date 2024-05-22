using System.Text.Json;
using ObsidianConfigWatcherService.Extensions;
using ObsidianConfigWatcherService.Models;
using ObsidianConfigWatcherService.Providers.Interfaces;

namespace ObsidianConfigWatcherService.Providers;

/// <summary>
/// Class that provides work with the Obsidian's configuration file
/// </summary>
internal class ObsidianConfigProvider : IProvider<ObsidianConfigModel>
{
    public const string FILENAME = "obsidian.json";
    private const string CONFIG_DIRECTORY_NAME = "obsidian";
    
    public static readonly string ObsidianConfigDirectoryPath;
    private static readonly string ObsidianConfigFilePath;

    static ObsidianConfigProvider()
    {
        ObsidianConfigDirectoryPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            CONFIG_DIRECTORY_NAME);
        ObsidianConfigFilePath = Path.Combine(ObsidianConfigDirectoryPath, FILENAME);
    }
    
    public ObsidianConfigModel Load()
    {
        if (!File.Exists(ObsidianConfigFilePath)) 
            throw new Exception("Obsidian configuration file not exist or service does not have sufficient permissions to read.");
        
        var rawConfig = File.ReadAllText(ObsidianConfigFilePath);
        return JsonSerializer.Deserialize<ObsidianConfigModel>(rawConfig) ?? 
            throw new Exception("Configuration file has some errors.");
    }
    
    public async void Save(ObsidianConfigModel value)
    {
        using (FileStream fileStream = new FileStream(ObsidianConfigFilePath, FileMode.Create, FileAccess.Write, FileShare.Read)){
            using (StreamWriter sw = new StreamWriter(fileStream)){
                var json = value.ToJson();
                await sw.WriteAsync(json);
            }
        }
    }
}