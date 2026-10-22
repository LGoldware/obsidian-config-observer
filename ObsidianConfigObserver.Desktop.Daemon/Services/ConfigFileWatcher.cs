using System.Threading.Channels;
using ObsidianConfigObserver.Contracts.Configuration.Events;
using ObsidianConfigObserver.Infrastructure.Helpers;
using SlimMessageBus;

namespace ObsidianConfigObserver.Desktop.Daemon.Services;

public class ConfigFileWatcher(
    IServiceProvider serviceProvider,
    PathCollectionHelper pathCollection,
    ILogger<ConfigFileWatcher> logger)
    : BackgroundService
{
    private FileSystemWatcher? fileWatcher;

    private readonly Channel<FileSystemEventArgs> eventsChannel = Channel.CreateUnbounded<FileSystemEventArgs>(
        new UnboundedChannelOptions
        {
            SingleReader = true,
            SingleWriter = true,
        });

    public override async Task StartAsync(CancellationToken cancellationToken)
    {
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

        await base.StartAsync(cancellationToken);
    }

    private async Task NotifyListeners(CancellationToken cancellationToken)
    {
        await using AsyncServiceScope scope = serviceProvider.CreateAsyncScope();
        IMessageBus messageBus = scope.ServiceProvider.GetRequiredService<IMessageBus>();
        await messageBus.Publish(new ConfigurationUpdatedEvent(), cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (File.Exists(pathCollection.ConfigurationFilePath))
        {
            await NotifyListeners(stoppingToken);
        }

        await foreach (FileSystemEventArgs eventArgs in eventsChannel.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                // solution of fileWatcher debounce
                await Task.Delay(200, stoppingToken);
                while (eventsChannel.Reader.TryRead(out _))
                {
                }
                
                await NotifyListeners(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (fileWatcher != null)
        {
            fileWatcher.EnableRaisingEvents = false;
            fileWatcher.Changed -= OnChanged;
            fileWatcher.Created -= OnChanged;
            fileWatcher.Error -= OnError;

            fileWatcher.Dispose();
        }

        eventsChannel.Writer.Complete();

        await base.StopAsync(cancellationToken);
    }

    private void OnChanged(object sender, FileSystemEventArgs e) => eventsChannel.Writer.TryWrite(e);

    private void OnError(object sender, ErrorEventArgs e) =>
        logger.LogError(e.GetException(), "Inner exception of FileSystemWatcher");
}