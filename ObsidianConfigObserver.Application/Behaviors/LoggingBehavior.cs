using System.Diagnostics;
using Microsoft.Extensions.Logging;
using SlimMessageBus;
using SlimMessageBus.Host.Interceptor;

namespace ObsidianConfigObserver.Application.Behaviors;

[DebuggerStepThrough]
internal class LoggingBehavior<TRequest, TResponse> : ISendInterceptor<TRequest, TResponse> where TRequest : notnull
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;
    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        this._logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }
    
    public async Task<TResponse> OnHandle(TRequest request, Func<Task<TResponse>> next, IProducerContext context)
    {
        _logger.LogInformation("Handling {@Request}", request);
        var response = await next().ConfigureAwait(false);
        _logger.LogInformation("Handled {@Request}", request);
        
        return response;
    }
}