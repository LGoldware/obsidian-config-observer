using SlimMessageBus;

namespace ObsidianConfigObserver.Contracts.Configuration.Commands;

public class UpdateConfigurationCommand : IRequest<Domain.Configuration.Configuration>
{
    public Domain.Configuration.Configuration? Configuration { get; set; }
}