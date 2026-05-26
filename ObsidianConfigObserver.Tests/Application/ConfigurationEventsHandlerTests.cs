using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;
using ObsidianConfigObserver.Application.Data;
using ObsidianConfigObserver.Contracts.Configuration.Events;
using ObsidianConfigObserver.Domain.Configuration;
using ObsidianConfigObserver.Tests.Tools;
using SlimMessageBus;

namespace ObsidianConfigObserver.Tests.Application;

public class ConfigurationEventsHandlerTests : UnitTests
{
    [Test]
    public async Task OnHandle_ShouldNormaliseAndUpdateConfigurationAndUpdateDesktopEntry_WhenCurrentConfigurationNotSet()
    {
        var memoryProvider = Substitute.For<IInMemoryProvider<Configuration>>();
        memoryProvider.Get().Returns(Task.FromResult<Configuration>(null));
        
        var config = new Configuration([
            new Vault("abcd1234",
                "/path/obsidian-name-space",
                0)
            {
                Open = true
            }
        ]);
        var fsProvider = Substitute.For<IFileSystemProvider<Configuration>>();
        fsProvider.ReadAsync().Returns(Task.FromResult(config));

        var desktopEntryService = Substitute.For<IDesktopEntryUpdaterService>();
        
        ConfigureServices((services, _) =>
        {
            services.Replace(ServiceDescriptor.Singleton(memoryProvider));
            services.Replace(ServiceDescriptor.Transient(_ => fsProvider));
            services.Replace(ServiceDescriptor.Transient(_ => memoryProvider));
            services.Replace(ServiceDescriptor.Transient(_ => desktopEntryService));
        });
        
        await ExecuteInScope(async (services) =>
        {
            var messageBus = services.GetRequiredService<IMessageBus>();
            await messageBus.Publish(new ConfigurationUpdatedEvent()).ConfigureAwait(false);
        });
        
        config.Vaults.Any(x => x.Open).Should().BeFalse();
        
        await memoryProvider.Received(1).Set(config);
        await fsProvider.Received(1).SaveAsync(config);
        await desktopEntryService.Received(1).UpdateAsync(config.Vaults);
    }
    
    [Test]
    public async Task OnHandle_ShouldNormaliseAndUpdateConfigurationAndUpdateDesktopEntry_WhenChangedCountOfVaultsAtNewConfiguration()
    {
        var currentConfig = new Configuration([
            new Vault("abcd1234",
                "/path/obsidian-name-space",
                0)
        ]);
        var newConfig = new Configuration([
            new Vault("abcd1234",
                "/path/obsidian-name-space",
                0),
            new Vault("4321dcba",
                "/path/obsidian-name-space",
                0)
            {
                Open = true
            }
        ]);
        var memoryProvider = Substitute.For<IInMemoryProvider<Configuration>>();
        memoryProvider.Get().Returns(Task.FromResult(currentConfig));
        
        var fsProvider = Substitute.For<IFileSystemProvider<Configuration>>();
        fsProvider.ReadAsync().Returns(Task.FromResult(newConfig));

        var desktopEntryService = Substitute.For<IDesktopEntryUpdaterService>();
        
        ConfigureServices((services, _) =>
        {
            services.Replace(ServiceDescriptor.Singleton(memoryProvider));
            services.Replace(ServiceDescriptor.Transient(_ => fsProvider));
            services.Replace(ServiceDescriptor.Transient(_ => memoryProvider));
            services.Replace(ServiceDescriptor.Transient(_ => desktopEntryService));
        });
        
        await ExecuteInScope(async (services) =>
        {
            var messageBus = services.GetRequiredService<IMessageBus>();
            await messageBus.Publish(new ConfigurationUpdatedEvent()).ConfigureAwait(false);
        });
        
        newConfig.Vaults.Any(x => x.Open).Should().BeFalse();
        
        await memoryProvider.Received(1).Set(newConfig);
        await fsProvider.Received(1).SaveAsync(newConfig);
        await desktopEntryService.Received(1).UpdateAsync(newConfig.Vaults);
    }
    
    [Test]
    public async Task OnHandle_ShouldNormaliseAndUpdateConfiguration_WhenNewConfigurationHasOpenPropertyOfAnyVault()
    {
        var currentConfig = new Configuration([
            new Vault("abcd1234",
                "/path/obsidian-name-space",
                0)
        ]);
        var newConfig = new Configuration([
            new Vault("abcd1234",
                "/path/obsidian-name-space",
                0)
            {
                Open = true
            }
        ]);
        var memoryProvider = Substitute.For<IInMemoryProvider<Configuration>>();
        memoryProvider.Get().Returns(Task.FromResult(currentConfig));
        
        var fsProvider = Substitute.For<IFileSystemProvider<Configuration>>();
        fsProvider.ReadAsync().Returns(Task.FromResult(newConfig));

        
        ConfigureServices((services, _) =>
        {
            services.Replace(ServiceDescriptor.Singleton(memoryProvider));
            services.Replace(ServiceDescriptor.Transient(_ => fsProvider));
            services.Replace(ServiceDescriptor.Transient(_ => memoryProvider));
        });
        
        await ExecuteInScope(async (services) =>
        {
            var messageBus = services.GetRequiredService<IMessageBus>();
            await messageBus.Publish(new ConfigurationUpdatedEvent()).ConfigureAwait(false);
        });
        
        newConfig.Vaults.Any(x => x.Open).Should().BeFalse();
        
        await memoryProvider.Received(1).Set(newConfig);
        await fsProvider.Received(1).SaveAsync(newConfig);
    }
    
    [Test]
    public async Task OnHandle_ShouldNothingToDo_WhenChangedNowObservableProperties()
    {
        var currentConfig = new Configuration([
            new Vault("abcd1234",
                "/path/obsidian-name-space",
                0)
        ]);
        var newConfig = new Configuration([
            new Vault("abcd1234",
                "/path/obsidian-name-space",
                0),
        ])
        {
            Frame = "hidden"
        };
        var memoryProvider = Substitute.For<IInMemoryProvider<Configuration>>();
        memoryProvider.Get().Returns(Task.FromResult(currentConfig));
        
        var fsProvider = Substitute.For<IFileSystemProvider<Configuration>>();
        fsProvider.ReadAsync().Returns(Task.FromResult(newConfig));

        var desktopEntryService = Substitute.For<IDesktopEntryUpdaterService>();
        
        ConfigureServices((services, _) =>
        {
            services.Replace(ServiceDescriptor.Singleton(memoryProvider));
            services.Replace(ServiceDescriptor.Transient(_ => fsProvider));
            services.Replace(ServiceDescriptor.Transient(_ => memoryProvider));
            services.Replace(ServiceDescriptor.Transient(_ => desktopEntryService));
        });
        
        await ExecuteInScope(async (services) =>
        {
            var messageBus = services.GetRequiredService<IMessageBus>();
            await messageBus.Publish(new ConfigurationUpdatedEvent()).ConfigureAwait(false);
        });
        
        newConfig.Vaults.Any(x => x.Open).Should().BeFalse();
        
        await memoryProvider.Received(0).Set(newConfig);
        await fsProvider.Received(0).SaveAsync(newConfig);
        await desktopEntryService.Received(0).UpdateAsync(newConfig.Vaults);
    }
    
    [Test]
    public async Task OnHandle_ShouldNothingToDo_WhenConfigurationIsSame()
    {
        var currentConfig = new Configuration([
            new Vault("abcd1234",
                "/path/obsidian-name-space",
                0)
        ]);
        var newConfig = new Configuration([
            new Vault("abcd1234",
                "/path/obsidian-name-space",
                0)
        ]);
        var memoryProvider = Substitute.For<IInMemoryProvider<Configuration>>();
        memoryProvider.Get().Returns(Task.FromResult(currentConfig));
        
        var fsProvider = Substitute.For<IFileSystemProvider<Configuration>>();
        fsProvider.ReadAsync().Returns(Task.FromResult(newConfig));

        var desktopEntryService = Substitute.For<IDesktopEntryUpdaterService>();
        
        ConfigureServices((services, _) =>
        {
            services.Replace(ServiceDescriptor.Singleton(memoryProvider));
            services.Replace(ServiceDescriptor.Transient(_ => fsProvider));
            services.Replace(ServiceDescriptor.Transient(_ => memoryProvider));
            services.Replace(ServiceDescriptor.Transient(_ => desktopEntryService));
        });
        
        await ExecuteInScope(async (services) =>
        {
            var messageBus = services.GetRequiredService<IMessageBus>();
            await messageBus.Publish(new ConfigurationUpdatedEvent()).ConfigureAwait(false);
        });
        
        newConfig.Vaults.Any(x => x.Open).Should().BeFalse();
        
        await memoryProvider.Received(0).Set(newConfig);
        await fsProvider.Received(0).SaveAsync(newConfig);
        await desktopEntryService.Received(0).UpdateAsync(newConfig.Vaults);
    }
}