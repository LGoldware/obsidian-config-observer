using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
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
    public async Task OnStart_ShouldPublishConfigurationUpdatedEventToMessageBus_WhenConfigFileExists()
    {
        ConfigureServices((services, _) =>
        {
            var messageBus = Substitute.For<IMessageBus>();
            services.Replace(ServiceDescriptor.Transient(_ => messageBus));
        });

        await ExecuteInScope(async (services) =>
        {
            await using var scope = services.CreateAsyncScope();
            var messageBus = scope.ServiceProvider.GetRequiredService<IMessageBus>();
            var pathCollection = services.GetRequiredService<PathCollectionHelper>();
            
            var configWatcherService = new ConfigFileWatcher(services, pathCollection);
            await configWatcherService.StartAsync(default!);
            
            await messageBus.Received(1).Publish(Arg.Any<ConfigurationUpdatedEvent>());
            
            await configWatcherService.StopAsync(default!);
        });
    }
    
    [Test]
    public async Task OnStart_ShouldNotPublishConfigurationUpdatedEventToMessageBus_WhenConfigFileNotExists()
    {
        ConfigureServices((services, _) =>
        {
            var messageBus = Substitute.For<IMessageBus>();
            services.Replace(ServiceDescriptor.Transient(_ => messageBus));
            
            var dictionary = new Dictionary<string, string>()
            {
                { "PathCollection:ConfigurationFilePath", 
                    Path.Combine(Directory.GetCurrentDirectory(), "not_existed_file.json") }
            };
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(dictionary)
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });

        await ExecuteInScope(async (services) =>
        {
            await using var scope = services.CreateAsyncScope();
            var messageBus = scope.ServiceProvider.GetRequiredService<IMessageBus>();
            var pathCollection = services.GetRequiredService<PathCollectionHelper>();
            
            var configWatcherService = new ConfigFileWatcher(services, pathCollection);
            await configWatcherService.StartAsync(default!);
            
            await messageBus.Received(0).Publish(Arg.Any<ConfigurationUpdatedEvent>());
            
            await configWatcherService.StopAsync(default!);
        });
    }
    
    [Test]
    public async Task OnStart_ShouldCreateDirectoryWithSubdirectoriesThatContainsConfiguration_WhenDirectoriesNotExist()
    {
        var configurationFilePath = Path.Combine(Directory.GetCurrentDirectory(), "directory1", "obsidian.json");

        if (Directory.Exists(Path.GetDirectoryName(configurationFilePath)))
        {
            Directory.Delete(Path.GetDirectoryName(configurationFilePath)!, true);
        }
        
        ConfigureServices((services, _) =>
        {
            var messageBus = Substitute.For<IMessageBus>();
            services.Replace(ServiceDescriptor.Transient(_ => messageBus));
            
            var dictionary = new Dictionary<string, string>()
            {
                { "PathCollection:ConfigurationFilePath", configurationFilePath }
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
            
            var configWatcherService = new ConfigFileWatcher(services, pathCollection);
            await configWatcherService.StartAsync(default!);
            await configWatcherService.StopAsync(default!);
        });

        var result = Directory.Exists(Path.GetDirectoryName(configurationFilePath));
        result.Should().BeTrue();
    }
}