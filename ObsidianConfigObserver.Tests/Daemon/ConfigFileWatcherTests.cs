using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using NSubstitute;
using ObsidianConfigObserver.Contracts.Configuration.Events;
using ObsidianConfigObserver.Desktop.Daemon.Services;
using ObsidianConfigObserver.Infrastructure.Helpers;
using ObsidianConfigObserver.Tests.Tools;
using SlimMessageBus;

namespace ObsidianConfigObserver.Tests.Daemon;

public class ConfigFileWatcherTests : UnitTests
{
    [Test]
    public async Task ExecuteAsync_ShouldPublishConfigurationUpdatedEventToMessageBus_WhenConfigFileExists()
    {
        ConfigureServices((services, _) =>
        {
            var messageBus = Substitute.For<IMessageBus>();
            services.Replace(ServiceDescriptor.Transient(_ => messageBus));
        });

        await ExecuteInScope(async (services) =>
        {
            using var tokenSource = new CancellationTokenSource();

            await using var scope = services.CreateAsyncScope();
            var messageBus = scope.ServiceProvider.GetRequiredService<IMessageBus>();
            var pathCollection = services.GetRequiredService<PathCollectionHelper>();
            var logger = services.GetService<ILogger<ConfigFileWatcher>>();

            var configWatcherService = new ConfigFileWatcher(services, pathCollection, logger);
            await configWatcherService.StartAsync(tokenSource.Token);

            await Task.Delay(200, tokenSource.Token);

            await messageBus.Received(1).Publish(Arg.Any<ConfigurationUpdatedEvent>(),
                cancellationToken: Arg.Any<CancellationToken>());

            await configWatcherService.StopAsync(tokenSource.Token);
        });
    }

    [Test]
    public async Task ExecuteAsync_ShouldNotPublishConfigurationUpdatedEventToMessageBus_WhenConfigFileNotExists()
    {
        ConfigureServices((services, _) =>
        {
            var messageBus = Substitute.For<IMessageBus>();
            services.Replace(ServiceDescriptor.Transient(_ => messageBus));

            var dictionary = new Dictionary<string, string>()
            {
                {
                    "PathCollection:ConfigurationFilePath",
                    Path.Combine(Directory.GetCurrentDirectory(), "not_existed_file.json")
                }
            };
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(dictionary)
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });

        await ExecuteInScope(async (services) =>
        {
            using var tokenSource = new CancellationTokenSource();
            await using var scope = services.CreateAsyncScope();
            var messageBus = scope.ServiceProvider.GetRequiredService<IMessageBus>();
            var pathCollection = services.GetRequiredService<PathCollectionHelper>();
            var logger = services.GetService<ILogger<ConfigFileWatcher>>();

            var configWatcherService = new ConfigFileWatcher(services, pathCollection, logger);
            await configWatcherService.StartAsync(tokenSource.Token);

            await Task.Delay(200, tokenSource.Token);

            await messageBus.Received(0).Publish(Arg.Any<ConfigurationUpdatedEvent>(),
                cancellationToken: Arg.Any<CancellationToken>());

            await configWatcherService.StopAsync(tokenSource.Token);
        });
    }

    [Test]
    public async Task OnStart_ShouldCreateDirectoryWithSubdirectoriesThatContainsConfiguration_WhenDirectoriesNotExist()
    {
        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "directory1", "obsidian.json");

        if (Directory.Exists(Path.GetDirectoryName(filePath)))
        {
            Directory.Delete(Path.GetDirectoryName(filePath)!, true);
        }

        ConfigureServices((services, _) =>
        {
            var messageBus = Substitute.For<IMessageBus>();
            services.Replace(ServiceDescriptor.Transient(_ => messageBus));

            var dictionary = new Dictionary<string, string>()
            {
                { "PathCollection:ConfigurationFilePath", filePath }
            };
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(dictionary)
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });

        await ExecuteInScope(async (services) =>
        {
            await using var scope = services.CreateAsyncScope();
            var pathCollection = services.GetRequiredService<PathCollectionHelper>();
            var logger = services.GetService<ILogger<ConfigFileWatcher>>();

            var configWatcherService = new ConfigFileWatcher(services, pathCollection, logger);
            await configWatcherService.StartAsync(CancellationToken.None);
            await configWatcherService.StopAsync(CancellationToken.None);
        });

        var result = Directory.Exists(Path.GetDirectoryName(filePath));
        result.Should().BeTrue();
    }

    [Test]
    public async Task OnFileChanged_ShouldPublishOnlyOnce_WhenMultipleEventsFireConcurrently()
    {
        var configurationFilePath = Path.Combine(Directory.GetCurrentDirectory(), "debounce_test.json");

        ConfigureServices((services, _) =>
        {
            var messageBus = Substitute.For<IMessageBus>();
            services.Replace(ServiceDescriptor.Transient(_ => messageBus));

            var dictionary = new Dictionary<string, string>()
            {
                {
                    "PathCollection:ConfigurationFilePath",
                    configurationFilePath
                }
            };
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(dictionary)
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });

        Directory.CreateDirectory(Path.GetDirectoryName(configurationFilePath)!);
        await File.WriteAllTextAsync(configurationFilePath, "{}");

        await ExecuteInScope(async (services) =>
        {
            await using var scope = services.CreateAsyncScope();
            var messageBus = scope.ServiceProvider.GetRequiredService<IMessageBus>();
            var pathCollection = scope.ServiceProvider.GetRequiredService<PathCollectionHelper>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<ConfigFileWatcher>>();

            using var tokenSource = new CancellationTokenSource();
            var configWatcherService = new ConfigFileWatcher(scope.ServiceProvider, pathCollection, logger);

            await configWatcherService.StartAsync(tokenSource.Token);

            await Task.Delay(50, tokenSource.Token);
            messageBus.ClearReceivedCalls();

            for (var i = 0; i < 3; i++)
            {
                await File.WriteAllTextAsync(configurationFilePath, $"{{\"version\": {i}}}", tokenSource.Token);
                await Task.Delay(15, tokenSource.Token);
            }

            await Task.Delay(300, tokenSource.Token);

            await messageBus.Received(1).Publish(
                Arg.Any<ConfigurationUpdatedEvent>(),
                cancellationToken: Arg.Any<CancellationToken>());

            await configWatcherService.StopAsync(tokenSource.Token);
        });

        if (File.Exists(configurationFilePath))
        {
            File.Delete(configurationFilePath);
        }
    }
}