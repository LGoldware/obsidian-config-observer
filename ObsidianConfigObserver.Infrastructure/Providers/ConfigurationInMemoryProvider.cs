using Microsoft.Extensions.DependencyInjection;
using ObsidianConfigObserver.Application.Data;
using ObsidianConfigObserver.Domain.Configuration;
using Scrutor;

namespace ObsidianConfigObserver.Infrastructure.Providers;

[ServiceDescriptor(typeof(IInMemoryProvider<Configuration>), ServiceLifetime.Singleton)]
internal class ConfigurationInMemoryProvider : IInMemoryProvider<Configuration>
{
    private volatile Configuration? config;
    
    public ValueTask<Configuration?> GetAsync()
    {
        return ValueTask.FromResult(config);
    }

    public ValueTask SetAsync(Configuration obj)
    {
        config = obj;
        return ValueTask.CompletedTask;
    }
}