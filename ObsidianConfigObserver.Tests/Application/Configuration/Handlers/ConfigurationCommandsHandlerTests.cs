using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;
using ObsidianConfigObserver.Application.Data;
using ObsidianConfigObserver.Contracts.Configuration.Commands;
using ObsidianConfigObserver.Contracts.Configuration.Events;
using ObsidianConfigObserver.Tests.Tools;
using SlimMessageBus;

namespace ObsidianConfigObserver.Tests.Application.Configuration.Handlers;

public class ConfigurationCommandsHandlerTests : UnitTests
{
    [Test]
    public async Task OnHandle_ShouldSaveInMemoryAndSaveInFile()
    {
        var memoryProvider = Substitute.For<IInMemoryProvider<ObsidianConfigObserver.Domain.Configuration.Configuration>>();
        var fsProvider = Substitute.For<IFileSystemProvider<ObsidianConfigObserver.Domain.Configuration.Configuration>>();
        var config = new ObsidianConfigObserver.Domain.Configuration.Configuration();
        var command = new UpdateConfigurationCommand()
        {
            Configuration = config
        };
        
        ConfigureServices((services, _) =>
        {
            services.Replace(ServiceDescriptor.Singleton(memoryProvider));
            services.Replace(ServiceDescriptor.Transient(_ => fsProvider));
        });
        
        await ExecuteInScope(async (services) =>
        {
            var messageBus = services.GetRequiredService<IMessageBus>();
            await messageBus.Publish(command).ConfigureAwait(false);
        });
        
        await memoryProvider.Received(1).SetAsync(config);
        await fsProvider.Received(1).SaveAsync(config);
    } 
}