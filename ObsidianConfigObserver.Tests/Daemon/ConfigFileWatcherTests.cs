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
    public async Task OnStart_ShouldPublishConfigurationUpdatedEventToMessageBus()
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
}