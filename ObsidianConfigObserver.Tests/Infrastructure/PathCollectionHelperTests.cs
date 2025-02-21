using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ObsidianConfigObserver.Infrastructure.Helpers;
using ObsidianConfigObserver.Tests.Tools;

namespace ObsidianConfigObserver.Tests.Infrastructure;

public class PathCollectionHelperTests : UnitTests
{
    [Test]
    public async Task Constructor_ShouldSetToConfigurationFilePathValueFromConfiguration_WhenConfigurationContainsValueOfConfigurationFilePathAndPathIsFull()
    {
        var expected = "/path/obsidian.json";
        
        ConfigureServices((services, _) =>
        {
            var dictionary = new Dictionary<string, string>()
            {
                { "PathCollection:ConfigurationFilePath", expected }
            };
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(dictionary)
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });
        
        await ExecuteInScope((services) =>
        {
            var config = services.GetRequiredService<IConfiguration>();
            var filePath = config.GetValue<string>("PathCollection:ConfigurationFilePath");
            
            filePath.Should().NotBeNullOrWhiteSpace();

            var pathCollection = services.GetService(typeof(PathCollectionHelper)) as PathCollectionHelper;
            pathCollection!.ConfigurationFilePath.Should().Be(expected);
            
            return Task.CompletedTask;
        });
    }
    
    [Test]
    public async Task Constructor_ShouldSetToConfigurationDirectoryValueFromConfiguration_WhenConfigurationContainsValueOfConfigurationFilePathAndPathIsFull()
    {
        
        var expected = "/path/obsidian.json";
        ConfigureServices((services, _) =>
        {
            var dictionary = new Dictionary<string, string>()
            {
                { "PathCollection:ConfigurationFilePath", expected }
            };
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(dictionary)
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });
        
        await ExecuteInScope((services) =>
        {
            var config = services.GetRequiredService<IConfiguration>();
            var filePath = config.GetValue<string>("PathCollection:ConfigurationFilePath");
            
            filePath.Should().NotBeNullOrWhiteSpace();

            var pathCollection = services.GetService(typeof(PathCollectionHelper)) as PathCollectionHelper;
            pathCollection!.ConfigurationDirectory.Should().Be(Path.GetDirectoryName(expected));
            
            return Task.CompletedTask;
        });
    }
    
    [Test]
    public async Task Constructor_ShouldSetToConfigurationFilePathValueEqualsCombinedFromCurrentDirectoryAndFileName_WhenConfigurationContainsValueOfConfigurationFilePathAndPathIsRelative()
    {
        var expected = Path.Combine(Directory.GetCurrentDirectory(), "obsidian.json");
        ConfigureServices((services, _) =>
        {
            var dictionary = new Dictionary<string, string>()
            {
                { "PathCollection:ConfigurationFilePath", "obsidian.json" }
            };
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(dictionary)
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });
        
        await ExecuteInScope((services) =>
        {
            var config = services.GetRequiredService<IConfiguration>();
            var filePath = config.GetValue<string>("PathCollection:ConfigurationFilePath");
            
            filePath.Should().NotBeNullOrWhiteSpace();

            var pathCollection = services.GetService(typeof(PathCollectionHelper)) as PathCollectionHelper;
            pathCollection!.ConfigurationFilePath.Should().Be(expected);
            
            return Task.CompletedTask;
        });
    }

    [Test]
    public async Task Constructor_ShouldSetToConfigurationDirectoryPathValueEqualsCurrentDirectory_WhenConfigurationContainsValueOfConfigurationFilePathAndPathIsRelative()
    {
        var expected = Directory.GetCurrentDirectory();

        ConfigureServices((services, _) =>
        {
            var dictionary = new Dictionary<string, string>()
            {
                { "PathCollection:ConfigurationFilePath", "obsidian.json" }
            };
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(dictionary)
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });
        
        await ExecuteInScope((services) =>
        {
            var config = services.GetRequiredService<IConfiguration>();
            var filePath = config.GetValue<string>("PathCollection:ConfigurationFilePath");
            
            filePath.Should().NotBeNullOrWhiteSpace();

            var pathCollection = services.GetService(typeof(PathCollectionHelper)) as PathCollectionHelper;
            pathCollection!.ConfigurationDirectory.Should().Be(expected);
            
            return Task.CompletedTask;
        });
    }
    
    [Test]
    public async Task Constructor_ShouldSetToConfigurationDirectoryValueEqualsCombinedFromApplicationSpecialFolderPathAndObsidianFolderName_WhenConfigurationNotContainsValueOfConfigurationFilePath()
    {
        var expected = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "obsidian");
        
        ConfigureServices((services, _) =>
        {
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>())
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });
        
        await ExecuteInScope((services) =>
        {
            var config = services.GetRequiredService<IConfiguration>();
            var filePath = config.GetValue<string>("PathCollection:ConfigurationFilePath");
            
            filePath.Should().BeNull();

            var pathCollection = services.GetService(typeof(PathCollectionHelper)) as PathCollectionHelper;
            pathCollection!.ConfigurationDirectory.Should().Be(expected);
            
            return Task.CompletedTask;
        });
    }
    
    [Test]
    public async Task Constructor_ShouldSetToConfigurationDirectoryValueEqualsCombinedFromApplicationSpecialFolderPathAndObsidianFolderName_WhenConfigurationContainsValueOfConfigurationFilePathAndIsNull()
    {
        var expected = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "obsidian");
        
        ConfigureServices((services, _) =>
        {
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>()
                {
                    { "PathCollection:ConfigurationFilePath" , null}
                })
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });
        
        await ExecuteInScope((services) =>
        {
            var config = services.GetRequiredService<IConfiguration>();
            var filePath = config.GetValue<string>("PathCollection:ConfigurationFilePath");
            
            filePath.Should().BeNull();

            var pathCollection = services.GetService(typeof(PathCollectionHelper)) as PathCollectionHelper;
            pathCollection!.ConfigurationDirectory.Should().Be(expected);
            
            return Task.CompletedTask;
        });
    }
    
    [Test]
    public async Task Constructor_ShouldSetToConfigurationDirectoryValueEqualsCombinedFromApplicationSpecialFolderPathAndObsidianFolderName_WhenConfigurationContainsValueOfConfigurationFilePathAndIsEmpty()
    {
        var expected = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "obsidian");
        
        ConfigureServices((services, _) =>
        {
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>()
                {
                    { "PathCollection:ConfigurationFilePath" , string.Empty}
                })
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });
        
        await ExecuteInScope((services) =>
        {
            var config = services.GetRequiredService<IConfiguration>();
            var filePath = config.GetValue<string>("PathCollection:ConfigurationFilePath");
            
            filePath.Should().BeEmpty();

            var pathCollection = services.GetService(typeof(PathCollectionHelper)) as PathCollectionHelper;
            pathCollection!.ConfigurationDirectory.Should().Be(expected);
            
            return Task.CompletedTask;
        });
    }
    
    [Test]
    public async Task Constructor_ShouldSetToConfigurationFilePathValueEqualsCombinedFromConfigurationDirectoryAndDefaultConfigFileName_WhenConfigurationNotContainsValueOfConfigurationFilePath()
    {
        var expected = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "obsidian", "obsidian.json");
        
        ConfigureServices((services, _) =>
        {
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>())
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });
        
        await ExecuteInScope((services) =>
        {
            var config = services.GetRequiredService<IConfiguration>();
            var filePath = config.GetValue<string>("PathCollection:ConfigurationFilePath");
            
            filePath.Should().BeNull();

            var pathCollection = services.GetService(typeof(PathCollectionHelper)) as PathCollectionHelper;
            pathCollection!.ConfigurationFilePath.Should().Be(expected);
            
            return Task.CompletedTask;
        });
    }
    
    [Test]
    public async Task Constructor_ShouldSetToConfigurationFilePathValueEqualsCombinedFromConfigurationDirectoryAndDefaultConfigFileName_WhenConfigurationNotContainsValueOfConfigurationFilePathAndIsNull()
    {
        var expected = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "obsidian", "obsidian.json");
        
        ConfigureServices((services, _) =>
        {
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>()
                {
                    { "PathCollection:ConfigurationFilePath" , null}
                })
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });
        
        await ExecuteInScope((services) =>
        {
            var config = services.GetRequiredService<IConfiguration>();
            var filePath = config.GetValue<string>("PathCollection:ConfigurationFilePath");
            
            filePath.Should().BeNull();

            var pathCollection = services.GetService(typeof(PathCollectionHelper)) as PathCollectionHelper;
            pathCollection!.ConfigurationFilePath.Should().Be(expected);
            
            return Task.CompletedTask;
        });
    }
    
    [Test]
    public async Task Constructor_ShouldSetToConfigurationFilePathValueEqualsCombinedFromConfigurationDirectoryAndDefaultConfigFileName_WhenConfigurationNotContainsValueOfConfigurationFilePathAndIsEmpty()
    {
        var expected = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "obsidian", "obsidian.json");
        
        ConfigureServices((services, _) =>
        {
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>()
                {
                    { "PathCollection:ConfigurationFilePath" , string.Empty}
                })
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });
        
        await ExecuteInScope((services) =>
        {
            var config = services.GetRequiredService<IConfiguration>();
            var filePath = config.GetValue<string>("PathCollection:ConfigurationFilePath");
            
            filePath.Should().BeEmpty();

            var pathCollection = services.GetService(typeof(PathCollectionHelper)) as PathCollectionHelper;
            pathCollection!.ConfigurationFilePath.Should().Be(expected);
            
            return Task.CompletedTask;
        });
    }

    [Test]
    public async Task Constructor_ShouldSetToUserDesktopEntryFilePathValueFromConfiguration_WhenConfigurationContainsValueOfUserDesktopEntryFilePathAndPathIsFull()
    {
        const string expected = "/path/user-obsidian.desktop";
        
        ConfigureServices((services, _) =>
        {
            var dictionary = new Dictionary<string, string>()
            {
                { "PathCollection:UserDesktopEntryFilePath", expected }
            };
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(dictionary)
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });
        
        await ExecuteInScope((services) =>
        {
            var config = services.GetRequiredService<IConfiguration>();
            var filePath = config.GetValue<string>("PathCollection:UserDesktopEntryFilePath");
            
            filePath.Should().NotBeNullOrWhiteSpace();
            
            var pathCollection = services.GetService(typeof(PathCollectionHelper)) as PathCollectionHelper;
            pathCollection!.UserDesktopEntryFilePath.Should().Be(expected);
            
            return Task.CompletedTask;
        });
    }
    
    [Test]
    public async Task Constructor_ShouldSetToUserDesktopEntryFilePathValueCombinedFromCurrentDirectoryAndFileName_WhenConfigurationContainsValueOfUserDesktopEntryFilePathAndPathIsRelative()
    {
        var expected = Path.Combine(Directory.GetCurrentDirectory(), "user-obsidian.desktop");
        
        ConfigureServices((services, _) =>
        {
            var dictionary = new Dictionary<string, string>()
            {
                { "PathCollection:UserDesktopEntryFilePath", "user-obsidian.desktop" }
            };
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(dictionary)
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });
        
        await ExecuteInScope((services) =>
        {
            var config = services.GetRequiredService<IConfiguration>();
            var filePath = config.GetValue<string>("PathCollection:UserDesktopEntryFilePath");
            
            filePath.Should().NotBeNullOrWhiteSpace();
            
            var pathCollection = services.GetService(typeof(PathCollectionHelper)) as PathCollectionHelper;
            pathCollection!.UserDesktopEntryFilePath.Should().Be(expected);
            
            return Task.CompletedTask;
        });
    }
    
    [Test]
    public async Task Constructor_ShouldSetToUserDesktopEntryFilePathValueEqualsCombinedFromLocalApplicationDataSpecialFolderPathAndNameApplicationFolderAndDefaultDesktopEntryFileName_WhenConfigurationNotContainsValueOfUserDesktopEntryFilePath()
    {
        var expected = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "applications",
            "obsidian.desktop");
        
        ConfigureServices((services, _) =>
        {
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>())
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });
        
        await ExecuteInScope((services) =>
        {
            var config = services.GetRequiredService<IConfiguration>();
            var filePath = config.GetValue<string>("PathCollection:UserDesktopEntryFilePath");
            
            filePath.Should().BeNull();
            
            var pathCollection = services.GetService(typeof(PathCollectionHelper)) as PathCollectionHelper;
            pathCollection!.UserDesktopEntryFilePath.Should().Be(expected);
            
            return Task.CompletedTask;
        });
    }
    
    [Test]
    public async Task Constructor_ShouldSetToUserDesktopEntryFilePathValueEqualsCombinedFromLocalApplicationDataSpecialFolderPathAndNameApplicationFolderAndDefaultDesktopEntryFileName_WhenConfigurationNotContainsValueOfUserDesktopEntryFilePathAndIsNull()
    {
        var expected = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "applications",
            "obsidian.desktop");
        
        ConfigureServices((services, _) =>
        {
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>()
                {
                    { "PathCollection:UserDesktopEntryFilePath" , null }
                })
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });
        
        await ExecuteInScope((services) =>
        {
            var config = services.GetRequiredService<IConfiguration>();
            var filePath = config.GetValue<string>("PathCollection:UserDesktopEntryFilePath");
            
            filePath.Should().BeNull();
            
            var pathCollection = services.GetService(typeof(PathCollectionHelper)) as PathCollectionHelper;
            pathCollection!.UserDesktopEntryFilePath.Should().Be(expected);
            
            return Task.CompletedTask;
        });
    }
    
    [Test]
    public async Task Constructor_ShouldSetToUserDesktopEntryFilePathValueEqualsCombinedFromLocalApplicationDataSpecialFolderPathAndNameApplicationFolderAndDefaultDesktopEntryFileName_WhenConfigurationNotContainsValueOfUserDesktopEntryFilePathAndIsEmpty()
    {
        var expected = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "applications",
            "obsidian.desktop");
        
        ConfigureServices((services, _) =>
        {
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>()
                {
                    { "PathCollection:UserDesktopEntryFilePath" , string.Empty }
                })
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });
        
        await ExecuteInScope((services) =>
        {
            var config = services.GetRequiredService<IConfiguration>();
            var filePath = config.GetValue<string>("PathCollection:UserDesktopEntryFilePath");
            
            filePath.Should().BeEmpty();
            
            var pathCollection = services.GetService(typeof(PathCollectionHelper)) as PathCollectionHelper;
            pathCollection!.UserDesktopEntryFilePath.Should().Be(expected);
            
            return Task.CompletedTask;
        });
    }
    
    [Test]
    public async Task Constructor_ShouldSetToCommonDesktopEntryFilePathValueEqualsCombinedFromCommonApplicationDataSpecialFolderPathAndNameApplicationFolderAndDefaultDesktopEntryFileName_WhenConfigurationNotContainsValueOfCommonDesktopEntryFilePath()
    {
        var expected = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "applications",
            "obsidian.desktop");
        
        ConfigureServices((services, _) =>
        {
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>())
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });
        
        await ExecuteInScope((services) =>
        {
            var config = services.GetRequiredService<IConfiguration>();
            var filePath = config.GetValue<string>("PathCollection:CommonDesktopEntryFilePath");
            
            filePath.Should().BeNull();
            
            var pathCollection = services.GetService(typeof(PathCollectionHelper)) as PathCollectionHelper;
            pathCollection!.CommonDesktopEntryFilePath.Should().Be(expected);
            
            return Task.CompletedTask;
        });
    }
    
    [Test]
    public async Task Constructor_ShouldSetToCommonDesktopEntryFilePathValueEqualsCombinedFromCommonApplicationDataSpecialFolderPathAndNameApplicationFolderAndDefaultDesktopEntryFileName_WhenConfigurationNotContainsValueOfCommonDesktopEntryFilePathAndIsNull()
    {
        var expected = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "applications",
            "obsidian.desktop");
        
        ConfigureServices((services, _) =>
        {
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>()
                {
                    { "PathCollection:CommonDesktopEntryFilePath" , null }
                })
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });
        
        await ExecuteInScope((services) =>
        {
            var config = services.GetRequiredService<IConfiguration>();
            var filePath = config.GetValue<string>("PathCollection:CommonDesktopEntryFilePath");
            
            filePath.Should().BeNull();
            
            var pathCollection = services.GetService(typeof(PathCollectionHelper)) as PathCollectionHelper;
            pathCollection!.CommonDesktopEntryFilePath.Should().Be(expected);
            
            return Task.CompletedTask;
        });
    }
    
    [Test]
    public async Task Constructor_ShouldSetToCommonDesktopEntryFilePathValueEqualsCombinedFromCommonApplicationDataSpecialFolderPathAndNameApplicationFolderAndDefaultDesktopEntryFileName_WhenConfigurationNotContainsValueOfCommonDesktopEntryFilePathAndIsEmpty()
    {
        var expected = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "applications",
            "obsidian.desktop");
        
        ConfigureServices((services, _) =>
        {
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>()
                {
                    { "PathCollection:CommonDesktopEntryFilePath" , string.Empty }
                })
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });
        
        await ExecuteInScope((services) =>
        {
            var config = services.GetRequiredService<IConfiguration>();
            var filePath = config.GetValue<string>("PathCollection:CommonDesktopEntryFilePath");
            
            filePath.Should().BeEmpty();
            
            var pathCollection = services.GetService(typeof(PathCollectionHelper)) as PathCollectionHelper;
            pathCollection!.CommonDesktopEntryFilePath.Should().Be(expected);
            
            return Task.CompletedTask;
        });
    }

    [Test]
    public async Task Constructor_ShouldSetToCommonDesktopEntryFilePathValueFromConfiguration_WhenConfigurationContainsValueOfCommonDesktopEntryFilePath()
    {
        var expected = Path.Combine(Directory.GetCurrentDirectory(), "common-obsidian.desktop");
        
        ConfigureServices((services, _) =>
        {
            var dictionary = new Dictionary<string, string>()
            {
                { "PathCollection:CommonDesktopEntryFilePath", "common-obsidian.desktop" }
            };
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(dictionary)
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });
        
        await ExecuteInScope((services) =>
        {
            var config = services.GetRequiredService<IConfiguration>();
            var filePath = config.GetValue<string>("PathCollection:CommonDesktopEntryFilePath");
            
            filePath.Should().NotBeNullOrWhiteSpace();
            
            var pathCollection = services.GetService(typeof(PathCollectionHelper)) as PathCollectionHelper;
            pathCollection!.CommonDesktopEntryFilePath.Should().Be(expected);
            
            return Task.CompletedTask;
        });
    }
    
    [Test]
    public async Task Constructor_ShouldSetToCommonDesktopEntryFilePathValueCombinedFromCurrentDirectoryAndFileName_WhenConfigurationContainsValueOfCommonDesktopEntryFilePathAndPathIsRelative()
    {
        var expected = Path.Combine(Directory.GetCurrentDirectory(), "common-obsidian.desktop");
        
        ConfigureServices((services, _) =>
        {
            var dictionary = new Dictionary<string, string>()
            {
                { "PathCollection:CommonDesktopEntryFilePath", "common-obsidian.desktop" }
            };
            IConfiguration mockConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(dictionary)
                .Build();
            services.Replace(ServiceDescriptor.Singleton(mockConfig));
        });
        
        await ExecuteInScope((services) =>
        {
            var config = services.GetRequiredService<IConfiguration>();
            var filePath = config.GetValue<string>("PathCollection:CommonDesktopEntryFilePath");
            
            filePath.Should().NotBeNullOrWhiteSpace();
            
            var pathCollection = services.GetService(typeof(PathCollectionHelper)) as PathCollectionHelper;
            pathCollection!.CommonDesktopEntryFilePath.Should().Be(expected);
            
            return Task.CompletedTask;
        });
    }
}