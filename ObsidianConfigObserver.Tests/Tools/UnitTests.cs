using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ObsidianConfigObserver.Tests.Tools;

[Category("Unit")]
public abstract class UnitTests
{
    private IServiceCollection services = new ServiceCollection { GlobalSetup.Services };

    protected void ConfigureServices(Action<IServiceCollection, IConfiguration> action)
    {
        services.ConfigureServices(action);
    }

    protected Task ExecuteInScope(Func<IServiceProvider, Task> action)
    {
        return services.ExecuteInScope(action);
    }

    [SetUp]
    protected void UnitTestsSetup()
    {
        services = new ServiceCollection { GlobalSetup.Services };
    }
}