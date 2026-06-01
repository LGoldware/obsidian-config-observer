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
    IOptions<JsonSerializerOptions> jsonOptions,
    PathCollectionHelper pathCollection) : IFileSystemProvider<Configuration>
{
    private readonly string path = pathCollection.ConfigurationFilePath;
    
    public async Task<Configuration?> ReadAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            if (!File.Exists(path))
            {
                logger.LogError("File does not exist: {path}", path);
                return null;
            }

            string raw = await File.ReadAllTextAsync(path, cancellationToken).ConfigureAwait(false);
            return JsonSerializer.Deserialize<Configuration>(raw, jsonOptions.Value);
        }
        catch (JsonException ex)
        {
            logger.LogError(ex, "File is empty or contains invalid JSON: {path}", path);
        }
        catch (UnauthorizedAccessException ex)
        {
            logger.LogError(ex, "Access denied: {path}", path);
        }
        catch (IOException ex)
        {
            logger.LogError(ex, "I/O error while reading file: {path}", path);
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "Unexpected error reading file: {path}", path);
        }

        return null;
    }

    public async Task SaveAsync(Configuration config, CancellationToken cancellationToken = default)
    {
        try
        {
            await using FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
            await using StreamWriter sw = new StreamWriter(fileStream);
        
            string json = JsonSerializer.Serialize(config, jsonOptions.Value);
            await sw.WriteAsync(json).ConfigureAwait(false);
        }
        catch (JsonException ex)
        {
            logger.LogError(ex, "JSON serialization error for file: {path}", path);
        }
        catch (UnauthorizedAccessException ex)
        {
            logger.LogError(ex, "Access denied: {path}", path);
        }
        catch (IOException ex)
        {
            logger.LogError(ex, "I/O error writing file: {path}", path);
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "Unexpected error writing file: {path}", path);
        }
    }
}