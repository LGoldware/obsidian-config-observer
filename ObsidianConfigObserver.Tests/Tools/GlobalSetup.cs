
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ObsidianConfigObserver.Tests.Tools;

public static class GlobalSetup
{
    internal static readonly IServiceCollection Services;
    internal static IConfiguration Configuration = default!;

    static GlobalSetup()
    {
        Services = new ServiceCollection();
    }

    public static IServiceProvider Setup(Action<IServiceCollection, IConfiguration>? action = default)
    {
        IConfigurationBuilder builder = new ConfigurationBuilder();
        builder.SetBasePath(Directory.GetCurrentDirectory());
        builder.AddJsonFile("appsettings.json", false);
        
        var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");
        if (!string.IsNullOrEmpty(environment))
        {
            builder.AddJsonFile($"appsettings.{environment}.json", false);
        }
        
        builder.AddEnvironmentVariables();
        
        Configuration = builder.Build();
        Services.AddSingleton(Configuration);
        
        action?.Invoke(Services, Configuration);
        
        return BuildServiceProvider(Services);
    }

    public static void TearDown()
    {
    }

    internal static IServiceProvider BuildServiceProvider(IServiceCollection services)
    {
        return services.BuildServiceProvider();
    }
}