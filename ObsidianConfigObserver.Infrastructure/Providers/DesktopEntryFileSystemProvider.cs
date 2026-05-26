using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ObsidianConfigObserver.Application.Data;
using ObsidianConfigObserver.Domain.DesktopEntry;
using ObsidianConfigObserver.Infrastructure.Converters;
using ObsidianConfigObserver.Infrastructure.Helpers;
using Scrutor;

namespace ObsidianConfigObserver.Infrastructure.Providers;

[ServiceDescriptor(typeof(IFileSystemProvider<DesktopEntry>), ServiceLifetime.Transient)]
public class DesktopEntryFileSystemProvider(
    PathCollectionHelper pathCollection,
    ILogger<DesktopEntryFileSystemProvider> logger,
    IIniConverter<DesktopEntry> entryConverter)
    : IFileSystemProvider<DesktopEntry>
{
    public async Task<DesktopEntry?> ReadAsync(CancellationToken cancellationToken = default)
    {
        string path = pathCollection.CommonDesktopEntryFilePath;

        try
        {
            if (!File.Exists(path))
            {
                logger.LogError("File does not exist: {Path}", path);
                return null;
            }

            string[] raw = await File.ReadAllLinesAsync(path, cancellationToken).ConfigureAwait(false);
            DesktopEntry entry = entryConverter.Deserialize(raw);

            return entry;
        }
        catch (KeyNotFoundException ex)
        {
            logger.LogError(ex, "File contains invalid structure: {Path}", path);
        }
        catch (UnauthorizedAccessException ex)
        {
            logger.LogError(ex, "Access denied: {Path}", path);
        }
        catch (IOException ex)
        {
            logger.LogError(ex, "I/O error while reading file: {Path}", path);
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "Unexpected error reading file: {Path}", path);
        }

        return null;
    }

    public async Task SaveAsync(DesktopEntry config, CancellationToken cancellationToken = default)
    {
        string path = pathCollection.UserDesktopEntryFilePath;

        try
        {
            string contents = entryConverter.Serialize(config);

            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await File.WriteAllTextAsync(path, contents, cancellationToken).ConfigureAwait(false);
        }
        catch (UnauthorizedAccessException ex)
        {
            logger.LogError(ex, "Access denied: {Path}", path);
        }
        catch (IOException ex)
        {
            logger.LogError(ex, "I/O error writing file: {Path}", path);
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex, "Unexpected error writing file: {Path}", path);
        }
    }
}