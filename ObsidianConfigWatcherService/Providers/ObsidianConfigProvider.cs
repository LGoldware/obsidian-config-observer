using System.Text.Json;
using ObsidianConfigWatcherService.Extensions;
using ObsidianConfigWatcherService.Models;
using ObsidianConfigWatcherService.Providers.Interfaces;

namespace ObsidianConfigWatcherService.Providers;

internal class ObsidianConfigProvider : IProvider<ObsidianConfigModel>
{
    public const string FileName = "obsidian.json";
    private const string ObsidianConfigDirectoryName = "obsidian";
    
    public static readonly string ObsidianConfigDirectoryPath;
    private static readonly string ObsidianConfigFilePath;

    static ObsidianConfigProvider()
    {
        ObsidianConfigDirectoryPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            ObsidianConfigDirectoryName);
        ObsidianConfigFilePath = Path.Combine(ObsidianConfigDirectoryPath, FileName);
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