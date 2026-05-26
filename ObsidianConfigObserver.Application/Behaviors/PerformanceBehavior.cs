using System.Diagnostics;
using Microsoft.Extensions.Logging;
using SlimMessageBus;
using SlimMessageBus.Host.Interceptor;

namespace ObsidianConfigObserver.Application.Behaviors;

[DebuggerStepThrough]
internal class PerformanceBehavior<TRequest, TResponse>(ILogger<PerformanceBehavior<TRequest, TResponse>> logger)
    : ISendInterceptor<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly Stopwatch timer = new();

    public async Task<TResponse> OnHandle(TRequest request, Func<Task<TResponse>> next, IProducerContext context)
    {
        timer.Start();
        TResponse response = await next().ConfigureAwait(false);
        timer.Stop();

        if (timer.ElapsedMilliseconds > 500)
        {
            logger.LogWarning("LONG EXECUTION ({ElapsedMilliseconds} milliseconds) {@Request}", timer.ElapsedMilliseconds, request);
        }
        
        return response;
    }
}