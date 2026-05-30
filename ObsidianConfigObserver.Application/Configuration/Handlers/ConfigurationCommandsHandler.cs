using ObsidianConfigObserver.Application.Data;
using ObsidianConfigObserver.Contracts.Configuration.Commands;
using SlimMessageBus;

namespace ObsidianConfigObserver.Application.Configuration.Handlers;

public class ConfigurationCommandsHandler(
    IFileSystemProvider<Domain.Configuration.Configuration> fsProvider,
    IInMemoryProvider<Domain.Configuration.Configuration> inMemoryProvider) : 
    IRequestHandler<UpdateConfigurationCommand, Domain.Configuration.Configuration>
{
    public async Task<Domain.Configuration.Configuration> OnHandle(UpdateConfigurationCommand request,
        CancellationToken cancellationToken)
    {
        await inMemoryProvider.SetAsync(request.Configuration).ConfigureAwait(false);
        await fsProvider.SaveAsync(request.Configuration, cancellationToken).ConfigureAwait(false);
        return request.Configuration;
    }
}