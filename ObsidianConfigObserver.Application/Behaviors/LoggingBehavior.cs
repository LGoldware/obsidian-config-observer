using System.Diagnostics;
using Microsoft.Extensions.Logging;
using SlimMessageBus;
using SlimMessageBus.Host.Interceptor;

namespace ObsidianConfigObserver.Application.Behaviors;

[DebuggerStepThrough]
internal class LoggingBehavior<TMessage>(ILogger<LoggingBehavior<TMessage>> logger)
    : IProducerInterceptor<TMessage>
{
    private readonly ILogger<LoggingBehavior<TMessage>> logger = 
        logger ?? throw new ArgumentNullException(nameof(logger));

    public async Task<object> OnHandle(TMessage message, Func<Task<object>> next, IProducerContext context)
    {
        logger.LogInformation("Producing {@Message} to {Path}", message, context.Path);
        object result = await next().ConfigureAwait(false);
        logger.LogInformation("Produced {@Message} to {Path}", message, context.Path);
        
        return result;
    }
}
