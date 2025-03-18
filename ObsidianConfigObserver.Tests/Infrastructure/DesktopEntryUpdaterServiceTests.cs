using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;
using ObsidianConfigObserver.Application.Data;
using ObsidianConfigObserver.Domain.Configuration;
using ObsidianConfigObserver.Infrastructure.Helpers;
using ObsidianConfigObserver.Tests.Tools;
using SlimMessageBus;

namespace ObsidianConfigObserver.Tests.Infrastructure;

public class DesktopEntryUpdaterServiceTests : UnitTests
{
    private const string ExpectedEntry = @"[Desktop Entry]
Name=Obsidian
Exec=/opt/Obsidian/obsidian %U
Terminal=false
Type=Application
Icon=obsidian
StartupWMClass=obsidian
Comment=Obsidian
MimeType=x-scheme-handler/obsidian;
Categories=Office;
Actions=open-abcd1234;open-4321dcba;

[Desktop Action open-abcd1234]
Name=Open ""obsidian-name1-space""
Exec=xdg-open obsidian://open?vault=abcd1234

[Desktop Action open-4321dcba]
Name=Open ""obsidian-name2-space""
Exec=xdg-open obsidian://open?vault=4321dcba
";
    
    [Test]
    public async Task UpdateEntry_SavedContentShouldBeEqualExpectedValue()
    {
        await ExecuteInScope(async (services) =>
        {
            var desktopEntryUpdater = services.GetRequiredService<IDesktopEntryUpdaterService>();

            var vaults = new List<Vault>()
            {
                new Vault("abcd1234", "/path/obsidian-name1-space", 0),
                new Vault("4321dcba", "/path/obsidian-name2-space", 0)
            };

            await desktopEntryUpdater.UpdateAsync(vaults);
            
            var pathCollection = services.GetRequiredService<PathCollectionHelper>();
            var entry = await File.ReadAllTextAsync(pathCollection.UserDesktopEntryFilePath).ConfigureAwait(false);
            entry.Should().Be(ExpectedEntry);
        });
    }
    
    [Test]
    public async Task UpdateEntry_ShouldCreateDirectoryWithSubdirectoriesThatContainsDesktopFiles_WhenDirectoriesNotExist()
    {
        var userDesktopFilePath = Path.Combine(Directory.GetCurrentDirectory(), "directory_with_user_desktop_entries", "user-obsidian.desktop");

        if (Directory.Exists(Path.GetDirectoryName(userDesktopFilePath)))
        {
            Directory.Delete(Path.GetDirectoryName(userDesktopFilePath)!, true);
        }
        
        ConfigureServices((services, _) =>
        {
            var messageBus = Substitute.For<IMessageBus>();
            services.Replace(ServiceDescriptor.Transient(_ => messageBus));
            
            var dictionary = new Dictionary<string, string>()
            {
                { "PathCollection:UserDesktopEntryFilePath", userDesktopFilePath },
                { "PathCollection:CommonDesktopEntryFilePath", "Resources/common-obsidian.desktop" }
            };
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(dictionary)
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });

        await ExecuteInScope(async (services) =>
        {
            var desktopEntryUpdater = services.GetRequiredService<IDesktopEntryUpdaterService>();

            var vaults = new List<Vault>()
            {
                new Vault("abcd1234", "/path/obsidian-name1-space", 0),
                new Vault("4321dcba", "/path/obsidian-name2-space", 0)
            };

            await desktopEntryUpdater.UpdateAsync(vaults);
        });

        var result = Directory.Exists(Path.GetDirectoryName(userDesktopFilePath));
        result.Should().BeTrue();
    }
}