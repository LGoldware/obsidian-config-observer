using ObsidianConfigObserver.Contracts.Configuration.Events;
using ObsidianConfigObserver.Infrastructure.Helpers;
using SlimMessageBus;

namespace ObsidianConfigObserver.Desktop.Daemon.Services;

public class ConfigFileWatcher(IServiceProvider serviceProvider, PathCollectionHelper pathCollection) : IHostedService
{
    private FileSystemWatcher? fileWatcher;
    
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (File.Exists(pathCollection.ConfigurationFilePath))
        {
            await using AsyncServiceScope scope = serviceProvider.CreateAsyncScope();
            IMessageBus messageBus = scope.ServiceProvider.GetRequiredService<IMessageBus>();
            await messageBus.Publish(new ConfigurationUpdatedEvent(), cancellationToken: cancellationToken)
                .ConfigureAwait(false);
        }

        Directory.CreateDirectory(Path.GetDirectoryName(pathCollection.ConfigurationFilePath)!);
        
        fileWatcher = new FileSystemWatcher()
        {
            Path = Path.GetDirectoryName(pathCollection.ConfigurationFilePath)!,
            Filter = Path.GetFileName(pathCollection.ConfigurationFilePath),
            NotifyFilter = NotifyFilters.CreationTime |
                           NotifyFilters.LastWrite |
                           NotifyFilters.Size
        };
        fileWatcher.Changed += OnChanged;
        fileWatcher.Created += OnChanged;
        fileWatcher.Error += OnError;
        
        fileWatcher.EnableRaisingEvents = true;
    }
    
    public Task StopAsync(CancellationToken cancellationToken)
    {
        fileWatcher!.EnableRaisingEvents = false;
        fileWatcher.Changed -= OnChanged;
        fileWatcher.Created -= OnChanged;
        fileWatcher.Error -= OnError;
            
        fileWatcher.Dispose();

        return Task.CompletedTask;
    }
    
    private void OnChanged(object sender, FileSystemEventArgs e)
    {
        using IServiceScope scope = serviceProvider.CreateScope();
        IMessageBus mediator = scope.ServiceProvider.GetRequiredService<IMessageBus>();
        mediator.Publish(new ConfigurationUpdatedEvent());
    }
    
    private void OnError(object sender, ErrorEventArgs e)
    {
        throw new ApplicationException(e.ToString());
    }
}