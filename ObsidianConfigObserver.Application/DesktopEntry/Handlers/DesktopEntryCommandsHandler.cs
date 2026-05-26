using Microsoft.Extensions.Logging;
using ObsidianConfigObserver.Application.Data;
using ObsidianConfigObserver.Contracts.DesktopEntry.Commands;
using ObsidianConfigObserver.Domain.DesktopEntry;
using SlimMessageBus;

namespace ObsidianConfigObserver.Application.DesktopEntry.Handlers;

public class DesktopEntryCommandsHandler(
    ILogger<DesktopEntryCommandsHandler> logger,
    IFileSystemProvider<Domain.DesktopEntry.DesktopEntry> fsProvider)
    : IRequestHandler<UpdateUserDesktopEntryCommand>
{
    public async Task OnHandle(UpdateUserDesktopEntryCommand request, CancellationToken cancellationToken)
    {
        var entry = await fsProvider.ReadAsync(cancellationToken).ConfigureAwait(false);

        if (entry is null)
        {
            logger.LogError("Cannot update desktop entry");
            return;
        }
        
        var actions = request.Vaults.Select(x => new DesktopEntryAction()
        {
            Id = $"open-{x.Id}",
            Name = $"Open \"{x.Path.Split("/").Last()}\"",
            Exec = $"xdg-open obsidian://open?vault={x.Id}"
        });
        entry.Actions.AddRange(actions);

        await fsProvider.SaveAsync(entry, cancellationToken).ConfigureAwait(false);
    }
}