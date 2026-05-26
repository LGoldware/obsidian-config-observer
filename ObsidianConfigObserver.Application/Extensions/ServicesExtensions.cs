using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ObsidianConfigObserver.Application.Behaviors;
using SlimMessageBus.Host;
using SlimMessageBus.Host.Interceptor;
using SlimMessageBus.Host.Memory;

namespace ObsidianConfigObserver.Application.Extensions;

public static class ServicesExtensions
{
    public static void AddApplicationLayer(this IServiceCollection services)
    {
        services.AddSlimMessageBus(builder =>
        {
            builder.WithProviderMemory()
                .AutoDeclareFrom(Assembly.GetExecutingAssembly())
                .AddServicesFromAssembly(Assembly.GetExecutingAssembly());
        });

        services.AddLogging();
        services.AddScoped(typeof(ISendInterceptor<,>), typeof(ValidationBehavior<,>));
        services.AddScoped(typeof(IProducerInterceptor<>), typeof(LoggingBehavior<>));
        services.AddScoped(typeof(ISendInterceptor<,>), typeof(PerformanceBehavior<,>));
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly(), includeInternalTypes: true);
    }
}