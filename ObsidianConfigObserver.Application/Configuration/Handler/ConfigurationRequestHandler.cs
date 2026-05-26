using ObsidianConfigObserver.Application.Data;
using ObsidianConfigObserver.Contracts.Configuration.Commands;
using ObsidianConfigObserver.Contracts.Configuration.Queries;
using SlimMessageBus;

namespace ObsidianConfigObserver.Application.Configuration.Handler;

internal class ConfigurationRequestHandler(
    IFileSystemProvider<Domain.Configuration.Configuration> fsProvider,
    IInMemoryProvider<Domain.Configuration.Configuration> inMemoryProvider) : 
    IRequestHandler<GetNewConfigurationQuery, Domain.Configuration.Configuration?>,
    IRequestHandler<GetCurrentConfigurationQuery, Domain.Configuration.Configuration?>,
    IRequestHandler<UpdateConfigurationCommand, Domain.Configuration.Configuration>
{
    public async Task<Domain.Configuration.Configuration?> OnHandle(GetNewConfigurationQuery request,
        CancellationToken cancellationToken) => await fsProvider.ReadAsync().ConfigureAwait(false);
    
    public async Task<Domain.Configuration.Configuration?> OnHandle(GetCurrentConfigurationQuery request, CancellationToken cancellationToken) =>
        await inMemoryProvider.Get().ConfigureAwait(false);

    public async Task<Domain.Configuration.Configuration> OnHandle(UpdateConfigurationCommand request,
        CancellationToken cancellationToken)
    {
        await inMemoryProvider.Set(request.Configuration!).ConfigureAwait(false);
        await fsProvider.SaveAsync(request.Configuration!).ConfigureAwait(false);
        return request.Configuration!;
    }
}