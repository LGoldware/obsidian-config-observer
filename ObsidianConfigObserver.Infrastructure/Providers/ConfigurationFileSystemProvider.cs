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
    public Task<Configuration?> Read()
    {
        if (!File.Exists(pathCollection.ConfigurationFilepath))
        {
            logger.LogInformation("Configuration file does not exist or the service does not have sufficient permissions to read.");
            return Task.FromResult<Configuration?>(null);
        }
        
        var rawConfig = File.ReadAllText(pathCollection.ConfigurationFilepath);
        var config = JsonSerializer.Deserialize<Configuration>(rawConfig, jsonSerializerOptions.Value);

        if (config is null)
        {
            logger.LogInformation("Configuration file is empty or contains invalid JSON.");
        }
        
        return Task.FromResult(config);
    }

    public async Task Save(Configuration config)
    {
        await using var fileStream = new FileStream(pathCollection.ConfigurationFilepath, FileMode.Create, FileAccess.Write, FileShare.None);
        await using var sw = new StreamWriter(fileStream);
        
        var json = JsonSerializer.Serialize(config, jsonSerializerOptions.Value);
        await sw.WriteAsync(json).ConfigureAwait(false);
    }
}