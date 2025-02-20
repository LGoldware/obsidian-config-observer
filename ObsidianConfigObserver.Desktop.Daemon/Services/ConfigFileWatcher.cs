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
            Filter = Path.GetFileName(pathCollection.ConfigurationFilepath),
            NotifyFilter = NotifyFilters.CreationTime |
                           NotifyFilters.LastAccess |
                           NotifyFilters.LastWrite |
                           NotifyFilters.Size
        };
        _fileWatcher.Changed += OnChanged;
        _fileWatcher.Created += OnChanged;
        _fileWatcher.EnableRaisingEvents = true;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        if (_fileWatcher is not null)
        {
            _fileWatcher.EnableRaisingEvents = false;
            _fileWatcher.Changed -= OnChanged;
            _fileWatcher.Created -= OnChanged;
            
            _fileWatcher.Dispose();
        }
        
        return Task.CompletedTask;
    }
    
    private void OnChanged(object sender, FileSystemEventArgs e)
    {
        using var scope = serviceProvider.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMessageBus>();

        mediator.Publish(new ConfigurationUpdatedEvent());
    }
}