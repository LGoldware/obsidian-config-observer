using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace ObsidianConfigObserver.Tests.Tools;

[Category("Unit")]
public abstract class UnitTests
{
    private IServiceCollection _services = new ServiceCollection { GlobalSetup.Services };

    protected void ConfigureServices(Action<IServiceCollection, IConfiguration> action)
    {
        _services.ConfigureServices(action);
    }

    protected Task ExecuteInScope(Func<IServiceProvider, Task> action)
    {
        return _services.ExecuteInScope(action);
    }

    [SetUp]
    protected void UnitTestsSetup()
    {
        _services = new ServiceCollection { GlobalSetup.Services };
    }
}