using ObsidianConfigObserver.Contracts.Configuration.Events;
using ObsidianConfigObserver.Infrastructure.Helpers;
using SlimMessageBus;

namespace ObsidianConfigObserver.Desktop.Daemon.Services;

public class ConfigFileWatcher(IServiceProvider serviceProvider, PathCollectionHelper pathCollection) : IHostedService
{
    private FileSystemWatcher? _fileWatcher;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = serviceProvider.CreateAsyncScope();
        var messageBus = scope.ServiceProvider.GetRequiredService<IMessageBus>();
        await messageBus.Publish(new ConfigurationUpdatedEvent(), cancellationToken: cancellationToken)
            .ConfigureAwait(false);
        
        _fileWatcher = new FileSystemWatcher()
        {
            Path = pathCollection.ConfigurationDirectory,
            Filter = Path.GetFileName(pathCollection.ConfigurationFilePath),
            NotifyFilter = NotifyFilters.CreationTime |
                           NotifyFilters.LastWrite |
                           NotifyFilters.Size
        };
        _fileWatcher.Changed += OnChanged;
        _fileWatcher.Error += OnError;
        
        _fileWatcher.EnableRaisingEvents = true;
    }
    
    public Task StopAsync(CancellationToken cancellationToken)
    {
        _fileWatcher!.EnableRaisingEvents = false;
        _fileWatcher.Changed -= OnChanged;
        _fileWatcher.Error -= OnError;
            
        _fileWatcher.Dispose();

        return Task.CompletedTask;
    }
    
    private void OnChanged(object sender, FileSystemEventArgs e)
    {
        using var scope = serviceProvider.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMessageBus>();

        mediator.Publish(new ConfigurationUpdatedEvent());
    }
    
    private void OnError(object sender, ErrorEventArgs e)
    {
        throw new ApplicationException(e.ToString());
    }
}