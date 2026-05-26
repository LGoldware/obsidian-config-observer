using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;
using ObsidianConfigObserver.Application.Data;
using ObsidianConfigObserver.Contracts.Configuration.Queries;
using ObsidianConfigObserver.Tests.Tools;
using SlimMessageBus;

namespace ObsidianConfigObserver.Tests.Application.Configuration.Handlers;

public class ConfigurationRequestsHandlerTests : UnitTests
{
    [Test]
    public async Task GetNewConfigurationQuery_OnHandle()
    {
        var fsProvider = Substitute.For<IFileSystemProvider<ObsidianConfigObserver.Domain.Configuration.Configuration>>();
        
        ConfigureServices((services, _) =>
        {
            services.Replace(ServiceDescriptor.Transient(_ => fsProvider));
        });
        
        await ExecuteInScope(async (services) =>
        {
            var messageBus = services.GetRequiredService<IMessageBus>();
            await messageBus.Publish(new GetNewConfigurationQuery()).ConfigureAwait(false);
        });

        await fsProvider.Received(1).ReadAsync();
    }

    [Test]
    public async Task GetCurrentConfigurationQuery_OnHandle()
    {
        var memoryProvider = Substitute.For<IInMemoryProvider<ObsidianConfigObserver.Domain.Configuration.Configuration>>();
        
        ConfigureServices((services, _) =>
        {
            services.Replace(ServiceDescriptor.Transient(_ => memoryProvider));
        });
        
        await ExecuteInScope(async (services) =>
        {
            var messageBus = services.GetRequiredService<IMessageBus>();
            await messageBus.Publish(new GetCurrentConfigurationQuery()).ConfigureAwait(false);
        });
        
        await memoryProvider.Received(1).GetAsync();
    }
}