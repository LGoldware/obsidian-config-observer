using System.Reflection;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using ObsidianConfigObserver.Domain.DesktopEntry;
using ObsidianConfigObserver.Infrastructure.Converters;
using Scrutor;
using SlimMessageBus.Host;
using SlimMessageBus.Host.Memory;

namespace ObsidianConfigObserver.Infrastructure.Extensions;

public static class ServicesExtensions
{
    public static void AddInfrastructureLayer(this IServiceCollection services)
    {
        services.AddLogging();
        services.Configure<JsonSerializerOptions>(options =>
        {
            options.Converters.Add(new ConfigurationConverter());
            options.PropertyNameCaseInsensitive = true;
        });
        services.Scan(x =>
        {
            x.FromAssemblies(Assembly.GetExecutingAssembly()).AddClasses(false)
                .UsingRegistrationStrategy(RegistrationStrategy.Skip).UsingAttributes();
        });
        services.AddSlimMessageBus(builder =>
        {
            builder.WithProviderMemory().AutoDeclareFrom(Assembly.GetExecutingAssembly())
                .AddServicesFromAssembly(Assembly.GetExecutingAssembly());
        });
        services.AddTransient<IIniConverter<DesktopEntry>>(_ => new DesktopEntryConverter());
    }
}