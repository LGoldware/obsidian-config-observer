using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;
using ObsidianConfigObserver.Application.Data;
using ObsidianConfigObserver.Contracts.DesktopEntry.Commands;
using ObsidianConfigObserver.Domain.Configuration;
using ObsidianConfigObserver.Tests.Tools;
using SlimMessageBus;

namespace ObsidianConfigObserver.Tests.Application.DesktopEntry.Handlers;

public class DesktopEntryCommandsHandlerTests : UnitTests
{
    [Test]
    public async Task OnHandle_ShouldFinishWithoutSave_WhenLoadedEntryIsNull()
    {
        var entityFsProvider =
            Substitute.For<IFileSystemProvider<ObsidianConfigObserver.Domain.DesktopEntry.DesktopEntry>>();
        entityFsProvider.ReadAsync()
            .Returns(Task.FromResult<ObsidianConfigObserver.Domain.DesktopEntry.DesktopEntry>(null));

        ConfigureServices((services, _) => { services.Replace(ServiceDescriptor.Transient(_ => entityFsProvider)); });

        await ExecuteInScope(async (services) =>
        {
            var messageBus = services.GetRequiredService<IMessageBus>();
            await messageBus.Publish(new UpdateUserDesktopEntryCommand()
            {
                Vaults = []
            }).ConfigureAwait(false);
        });

        await entityFsProvider.Received(1).ReadAsync();
        await entityFsProvider.Received(0)
            .SaveAsync(Arg.Any<ObsidianConfigObserver.Domain.DesktopEntry.DesktopEntry>());
    }

    [Test]
    public async Task OnHandle_ShouldSaveWithActions()
    {
        var entry = new ObsidianConfigObserver.Domain.DesktopEntry.DesktopEntry()
        {
            Name = string.Empty,
            Type = string.Empty,
            Exec = string.Empty
        };
        var entityFsProvider =
            Substitute.For<IFileSystemProvider<ObsidianConfigObserver.Domain.DesktopEntry.DesktopEntry>>();
        entityFsProvider.ReadAsync().Returns(Task.FromResult(entry));

        var command = new UpdateUserDesktopEntryCommand()
        {
            Vaults =
            [
                new Vault("abcd1234", "/path/obsidian-vault", 0)
            ]
        };

        ConfigureServices((services, _) => { services.Replace(ServiceDescriptor.Transient(_ => entityFsProvider)); });

        await ExecuteInScope(async (services) =>
        {
            var messageBus = services.GetRequiredService<IMessageBus>();
            await messageBus.Publish(command).ConfigureAwait(false);
        });

        var action = entry.Actions.First();
        action.Id.Should().Be("open-abcd1234");
        action.Name.Should().Be("Open \"obsidian-vault\"");
        action.Exec.Should().Be("xdg-open obsidian://open?vault=abcd1234");

        await entityFsProvider.Received(1).ReadAsync();
        await entityFsProvider.Received(1)
            .SaveAsync(Arg.Any<ObsidianConfigObserver.Domain.DesktopEntry.DesktopEntry>());
    }
}