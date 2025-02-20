using System.Diagnostics;
using FluentValidation;
using FluentValidation.Results;
using ObsidianConfigObserver.Application.Exceptions;
using SlimMessageBus;
using SlimMessageBus.Host.Interceptor;

namespace ObsidianConfigObserver.Application.Behaviors;

[DebuggerStepThrough]
internal class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : ISendInterceptor<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators =
        validators ?? throw new ArgumentNullException(nameof(validators), $"{nameof(validators)} is null.");

    public async Task<TResponse> OnHandle(TRequest request, Func<Task<TResponse>> next, IProducerContext context)
    {
        ValidationContext<TRequest> validationContext = new (request);
        ValidationResult[] validationResults = await Task.WhenAll(_validators.Select(v => v.ValidateAsync(validationContext))).ConfigureAwait(false);

        if (validationResults.Any(x => !x.IsValid))
        {
            string[] failures = validationResults.SelectMany(x => x.Errors).Select(x => x.ErrorMessage).ToArray();
            if (failures.Any())
            {
                throw new ApplicationValidationException(failures);
            }
        }
        
        return await next().ConfigureAwait(false);
    }
}