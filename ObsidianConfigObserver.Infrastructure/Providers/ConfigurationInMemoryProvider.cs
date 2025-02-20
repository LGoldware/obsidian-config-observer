using Microsoft.Extensions.DependencyInjection;
using ObsidianConfigObserver.Application.Data;
using ObsidianConfigObserver.Domain.Configuration;
using Scrutor;

namespace ObsidianConfigObserver.Infrastructure.Providers;

[ServiceDescriptor(typeof(IInMemoryProvider<Configuration>), ServiceLifetime.Singleton)]
internal class ConfigurationInMemoryProvider : IInMemoryProvider<Configuration>
{
    private Configuration? _configuration;
    
    public Task<Configuration?> Get()
    {
        return Task.FromResult(_configuration);
    }

    public Task Set(Configuration obj)
    {
        _configuration = obj;
        return Task.CompletedTask;
    }
}