using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ObsidianConfigObserver.Tests.Tools;

public static class Extensions
{
    internal static void ConfigureServices(this IServiceCollection services,
        Action<IServiceCollection, IConfiguration> action)
    {
        action(services, GlobalSetup.Configuration);
    }

    internal static async Task ExecuteInScope(this IServiceCollection services, Func<IServiceProvider, Task> action)
    {
        using var scope = GlobalSetup.BuildServiceProvider(services).CreateScope();
        await action(scope.ServiceProvider);
    }
}