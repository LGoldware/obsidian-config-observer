using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ObsidianConfigObserver.Application.Data;
using ObsidianConfigObserver.Domain.Configuration;
using ObsidianConfigObserver.Tests.Tools;

namespace ObsidianConfigObserver.Tests.Infrastructure.Providers;

public class ConfigurationFileSystemProviderTests : UnitTests
{
    [Test]
    public async Task ReadAsync_ShouldReturnNull_WhenFileNotFound()
    {
        ConfigureServices((services, _) =>
        {
            Dictionary<string, string> dictionary = new ()
            {
                { "PathCollection:ConfigurationFilePath", "/path/obsidian.json" }
            };
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(dictionary)
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });
        
        await ExecuteInScope(async (services) =>
        {
            var provider = services.GetService(typeof(IFileSystemProvider<Configuration>)) as  IFileSystemProvider<Configuration>;
            var result = await provider!.ReadAsync();
            
            result.Should().BeNull();
        });
    }
}