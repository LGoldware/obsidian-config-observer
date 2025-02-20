using ObsidianConfigObserver.Application.Extensions;
using ObsidianConfigObserver.Infrastructure.Extensions;

namespace ObsidianConfigObserver.Tests;

[SetUpFixture]
public class GlobalSetup
{
    [OneTimeSetUp]
    public void Setup()
    {
        Tools.GlobalSetup.Setup((services, _) =>
        {
            services.AddApplicationLayer();
            services.AddInfrastructureLayer();
        });
    }

    [OneTimeTearDown]
    public void TearDown()
    {
        Tools.GlobalSetup.TearDown();
    }
}