using ObsidianConfigObserver.Application.Data;
using ObsidianConfigObserver.Contracts.Configuration.Queries;
using SlimMessageBus;

namespace ObsidianConfigObserver.Application.Configuration.Handlers;

internal class ConfigurationRequestHandler(
    IFileSystemProvider<Domain.Configuration.Configuration> fsProvider,
    IInMemoryProvider<Domain.Configuration.Configuration> inMemoryProvider) :
    IRequestHandler<GetNewConfigurationQuery, Domain.Configuration.Configuration?>,
    IRequestHandler<GetCurrentConfigurationQuery, Domain.Configuration.Configuration?>
{
    public Task<Domain.Configuration.Configuration?> OnHandle(GetNewConfigurationQuery request,
        CancellationToken cancellationToken) => fsProvider.ReadAsync(cancellationToken);

    public async Task<Domain.Configuration.Configuration?> OnHandle(GetCurrentConfigurationQuery request,
        CancellationToken cancellationToken) => await inMemoryProvider.GetAsync();
}