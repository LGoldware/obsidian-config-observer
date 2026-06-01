using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;
using ObsidianConfigObserver.Application.Data;
using ObsidianConfigObserver.Contracts.Configuration.Events;
using ObsidianConfigObserver.Domain.Configuration;
using ObsidianConfigObserver.Tests.Tools;
using SlimMessageBus;

namespace ObsidianConfigObserver.Tests.Application.Configuration.Handlers;

public class ConfigurationEventsHandlerTests : UnitTests
{
    [Test]
    public async Task OnHandle_ShouldNormaliseAndUpdateConfigurationAndUpdateDesktopEntry_WhenCurrentConfigurationIsNull()
    {
        var configMemoryProvider = Substitute.For<IInMemoryProvider<ObsidianConfigObserver.Domain.Configuration.Configuration>>();
        configMemoryProvider.GetAsync().Returns(ValueTask.FromResult<ObsidianConfigObserver.Domain.Configuration.Configuration>(null));
        
        var config = new ObsidianConfigObserver.Domain.Configuration.Configuration([
            new Vault("abcd1234",
                "/path/obsidian-name-space",
                0)
            {
                Open = true
            }
        ]);
        var configFsProvider = Substitute.For<IFileSystemProvider<ObsidianConfigObserver.Domain.Configuration.Configuration>>();
        configFsProvider.ReadAsync().Returns(Task.FromResult(config));

        var entity = new ObsidianConfigObserver.Domain.DesktopEntry.DesktopEntry()
        {
            Name = "Obsidian",
            Type = "Type",
            Exec = "/path/obsidian"
        };
        var entityFsProvider = Substitute.For<IFileSystemProvider<ObsidianConfigObserver.Domain.DesktopEntry.DesktopEntry>>();
        entityFsProvider.ReadAsync().Returns(Task.FromResult(entity));

        ConfigureServices((services, _) =>
        {
            services.Replace(ServiceDescriptor.Transient(_ => configFsProvider));
            services.Replace(ServiceDescriptor.Transient(_ => configMemoryProvider));
            services.Replace(ServiceDescriptor.Transient(_ => entityFsProvider));
        });
        
        await ExecuteInScope(async (services) =>
        {
            var messageBus = services.GetRequiredService<IMessageBus>();
            await messageBus.Publish(new ConfigurationUpdatedEvent()).ConfigureAwait(false);
        });
        
        config.Vaults.Any(x => x.Open).Should().BeFalse();
        
        await configMemoryProvider.Received(1).SetAsync(config);
        await configFsProvider.Received(1).SaveAsync(config);
        await entityFsProvider.Received(1).ReadAsync();
        await entityFsProvider.Received(1).SaveAsync(Arg.Any<ObsidianConfigObserver.Domain.DesktopEntry.DesktopEntry>());
    }
    
    [Test]
    public async Task OnHandle_ShouldNormaliseAndUpdateConfigurationAndUpdateDesktopEntry_WhenChangedCountOfVaultsAtNewConfiguration()
    {
        var currentConfig = new ObsidianConfigObserver.Domain.Configuration.Configuration([
            new Vault("abcd1234",
                "/path/obsidian-name-space",
                0)
        ]);
        var newConfig = new ObsidianConfigObserver.Domain.Configuration.Configuration([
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
        var memoryProvider = Substitute.For<IInMemoryProvider<ObsidianConfigObserver.Domain.Configuration.Configuration>>();
        memoryProvider.GetAsync().Returns(ValueTask.FromResult(currentConfig));
        
        var fsProvider = Substitute.For<IFileSystemProvider<ObsidianConfigObserver.Domain.Configuration.Configuration>>();
        fsProvider.ReadAsync().Returns(Task.FromResult(newConfig));
        
        var entity = new ObsidianConfigObserver.Domain.DesktopEntry.DesktopEntry()
        {
            Name = "Obsidian",
            Type = "Type",
            Exec = "/path/obsidian"
        };
        var entityFsProvider = Substitute.For<IFileSystemProvider<ObsidianConfigObserver.Domain.DesktopEntry.DesktopEntry>>();
        entityFsProvider.ReadAsync().Returns(Task.FromResult(entity));

        ConfigureServices((services, _) =>
        {
            services.Replace(ServiceDescriptor.Transient(_ => fsProvider));
            services.Replace(ServiceDescriptor.Transient(_ => memoryProvider));
            services.Replace(ServiceDescriptor.Transient(_ => entityFsProvider));
        });
        
        await ExecuteInScope(async (services) =>
        {
            var messageBus = services.GetRequiredService<IMessageBus>();
            await messageBus.Publish(new ConfigurationUpdatedEvent()).ConfigureAwait(false);
        });
        
        newConfig.Vaults.Any(x => x.Open).Should().BeFalse();
        
        await memoryProvider.Received(1).SetAsync(newConfig);
        await fsProvider.Received(1).SaveAsync(newConfig);
        await entityFsProvider.Received(1).ReadAsync();
        await entityFsProvider.Received(1).SaveAsync(Arg.Any<ObsidianConfigObserver.Domain.DesktopEntry.DesktopEntry>());
    }
    
    [Test]
    public async Task OnHandle_ShouldNormaliseAndUpdateConfiguration_WhenNewConfigurationHasOpenPropertyOfAnyVault()
    {
        var currentConfig = new ObsidianConfigObserver.Domain.Configuration.Configuration([
            new Vault("abcd1234",
                "/path/obsidian-name-space",
                0)
        ]);
        var newConfig = new ObsidianConfigObserver.Domain.Configuration.Configuration([
            new Vault("abcd1234",
                "/path/obsidian-name-space",
                0)
            {
                Open = true
            }
        ]);
        var memoryProvider = Substitute.For<IInMemoryProvider<ObsidianConfigObserver.Domain.Configuration.Configuration>>();
        memoryProvider.GetAsync().Returns(ValueTask.FromResult(currentConfig));
        
        var fsProvider = Substitute.For<IFileSystemProvider<ObsidianConfigObserver.Domain.Configuration.Configuration>>();
        fsProvider.ReadAsync().Returns(Task.FromResult(newConfig));
        
        ConfigureServices((services, _) =>
        {
            services.Replace(ServiceDescriptor.Transient(_ => fsProvider));
            services.Replace(ServiceDescriptor.Transient(_ => memoryProvider));
        });
        
        await ExecuteInScope(async (services) =>
        {
            var messageBus = services.GetRequiredService<IMessageBus>();
            await messageBus.Publish(new ConfigurationUpdatedEvent()).ConfigureAwait(false);
        });
        
        newConfig.Vaults.Any(x => x.Open).Should().BeFalse();
        
        await memoryProvider.Received(1).SetAsync(newConfig);
        await fsProvider.Received(1).SaveAsync(newConfig);
    }
    
    [Test]
    public async Task OnHandle_ShouldNothingToDo_WhenChangedNowObservableProperties()
    {
        var currentConfig = new ObsidianConfigObserver.Domain.Configuration.Configuration([
            new Vault("abcd1234",
                "/path/obsidian-name-space",
                0)
        ]);
        var newConfig = new ObsidianConfigObserver.Domain.Configuration.Configuration([
            new Vault("abcd1234",
                "/path/obsidian-name-space",
                0),
        ])
        {
            Frame = "hidden"
        };
        var memoryProvider = Substitute.For<IInMemoryProvider<ObsidianConfigObserver.Domain.Configuration.Configuration>>();
        memoryProvider.GetAsync().Returns(ValueTask.FromResult(currentConfig));
        
        var fsProvider = Substitute.For<IFileSystemProvider<ObsidianConfigObserver.Domain.Configuration.Configuration>>();
        fsProvider.ReadAsync().Returns(Task.FromResult(newConfig));

        
        ConfigureServices((services, _) =>
        {
            services.Replace(ServiceDescriptor.Transient(_ => fsProvider));
            services.Replace(ServiceDescriptor.Transient(_ => memoryProvider));
        });
        
        await ExecuteInScope(async (services) =>
        {
            var messageBus = services.GetRequiredService<IMessageBus>();
            await messageBus.Publish(new ConfigurationUpdatedEvent()).ConfigureAwait(false);
        });
        
        newConfig.Vaults.Any(x => x.Open).Should().BeFalse();
        
        await memoryProvider.Received(0).SetAsync(newConfig);
        await fsProvider.Received(0).SaveAsync(newConfig);
    }
    
    [Test]
    public async Task OnHandle_ShouldNothingToDo_WhenConfigurationIsSame()
    {
        var currentConfig = new ObsidianConfigObserver.Domain.Configuration.Configuration([
            new Vault("abcd1234",
                "/path/obsidian-name-space",
                0)
        ]);
        var newConfig = new ObsidianConfigObserver.Domain.Configuration.Configuration([
            new Vault("abcd1234",
                "/path/obsidian-name-space",
                0)
        ]);
        var memoryProvider = Substitute.For<IInMemoryProvider<ObsidianConfigObserver.Domain.Configuration.Configuration>>();
        memoryProvider.GetAsync().Returns(ValueTask.FromResult(currentConfig));
        
        var fsProvider = Substitute.For<IFileSystemProvider<ObsidianConfigObserver.Domain.Configuration.Configuration>>();
        fsProvider.ReadAsync().Returns(Task.FromResult(newConfig));

        ConfigureServices((services, _) =>
        {
            services.Replace(ServiceDescriptor.Transient(_ => fsProvider));
            services.Replace(ServiceDescriptor.Transient(_ => memoryProvider));
        });
        
        await ExecuteInScope(async (services) =>
        {
            var messageBus = services.GetRequiredService<IMessageBus>();
            await messageBus.Publish(new ConfigurationUpdatedEvent()).ConfigureAwait(false);
        });
        
        newConfig.Vaults.Any(x => x.Open).Should().BeFalse();
        
        await memoryProvider.Received(0).SetAsync(newConfig);
        await fsProvider.Received(0).SaveAsync(newConfig);
    }
}