using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;
using ObsidianConfigObserver.Application.Data;
using ObsidianConfigObserver.Domain.DesktopEntry;
using ObsidianConfigObserver.Tests.Tools;
using SlimMessageBus;

namespace ObsidianConfigObserver.Tests.Infrastructure.Providers;

public class DesktopEntryFileSystemProviderTests : UnitTests
{
    [Test]
    public async Task ReadAsync_ShouldReturnNull_WhenFileNotFound()
    {
        ConfigureServices((services, _) =>
        {
            Dictionary<string, string> dictionary = new ()
            {
                { "PathCollection:CommonDesktopEntryFilePath", "/path/entry.desktop" }
            };
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(dictionary)
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });
        
        await ExecuteInScope(async (services) =>
        {
            var provider = services.GetRequiredService<IFileSystemProvider<DesktopEntry>>();
            var result = await provider!.ReadAsync();
            
            result.Should().BeNull();
        });
    }

    [Test]
    public async Task
        SaveAsync_ShouldCreateDirectoryWithSubdirectoriesThatContainsDesktopFiles_WhenDirectoriesNotExist()
    {
        var userDesktopFilePath = Path.Combine(Directory.GetCurrentDirectory(), "directory_with_user_desktop_entries",
            "user-obsidian.desktop");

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
            var provider = services.GetRequiredService<IFileSystemProvider<DesktopEntry>>();
            var entry = await provider.ReadAsync();
            await provider.SaveAsync(entry);
        });

        var result = Directory.Exists(Path.GetDirectoryName(userDesktopFilePath));
        result.Should().BeTrue();
    }
}