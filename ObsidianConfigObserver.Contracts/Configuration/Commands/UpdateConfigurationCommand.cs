using SlimMessageBus;

namespace ObsidianConfigObserver.Contracts.Configuration.Commands;

public class UpdateConfigurationCommand : IRequest<Domain.Configuration.Configuration>
{
    public required Domain.Configuration.Configuration Configuration { get; init; }
}