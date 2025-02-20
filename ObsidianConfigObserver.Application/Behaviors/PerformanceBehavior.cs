using System.Diagnostics;
using Microsoft.Extensions.Logging;
using SlimMessageBus;
using SlimMessageBus.Host.Interceptor;

namespace ObsidianConfigObserver.Application.Behaviors;

[DebuggerStepThrough]
internal class PerformanceBehavior<TRequest, TResponse> : ISendInterceptor<TRequest, TResponse> where TRequest : notnull
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;
    private readonly Stopwatch _timer;

    public PerformanceBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _timer = new Stopwatch();
        _logger = logger;
    }
    
    public async Task<TResponse> OnHandle(TRequest request, Func<Task<TResponse>> next, IProducerContext context)
    {
        _timer.Start();
        var response = await next().ConfigureAwait(false);
        _timer.Stop();

        if (_timer.ElapsedMilliseconds > 500)
        {
            _logger.LogWarning("LONG EXECUTION ({ElapsedMilliseconds} milliseconds) {@Request}", _timer.ElapsedMilliseconds, request);
        }
        
        return response;
    }
}