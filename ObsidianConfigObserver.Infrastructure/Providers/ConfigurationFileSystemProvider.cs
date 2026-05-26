using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ObsidianConfigObserver.Application.Data;
using ObsidianConfigObserver.Domain.Configuration;
using ObsidianConfigObserver.Infrastructure.Helpers;
using Scrutor;

namespace ObsidianConfigObserver.Infrastructure.Providers;

[ServiceDescriptor(typeof(IFileSystemProvider<Configuration>), ServiceLifetime.Transient)]
internal class ConfigurationFileSystemProvider(
    ILogger<ConfigurationFileSystemProvider> logger,
    IOptions<JsonSerializerOptions> jsonSerializerOptions,
    PathCollectionHelper pathCollection) : IFileSystemProvider<Configuration>
{
    public async Task<Configuration?> ReadAsync()
    {
        if (!File.Exists(pathCollection.ConfigurationFilePath))
        {
            logger.LogInformation("Configuration file does not exist or the service does not have sufficient permissions to read.");
            return null;
        }
        
        var rawConfig = await File.ReadAllTextAsync(pathCollection.ConfigurationFilePath);
        var config = JsonSerializer.Deserialize<Configuration>(rawConfig, jsonSerializerOptions.Value);

        if (config is null)
        {
            logger.LogInformation("Configuration file is empty or contains invalid JSON.");
        }
        
        return config;
    }

    public async Task SaveAsync(Configuration config)
    {
        await using var fileStream = new FileStream(pathCollection.ConfigurationFilePath, FileMode.Create, FileAccess.Write, FileShare.None);
        await using var sw = new StreamWriter(fileStream);
        
        var json = JsonSerializer.Serialize(config, jsonSerializerOptions.Value);
        await sw.WriteAsync(json).ConfigureAwait(false);
    }
}