using System.Text.Json;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using ObsidianConfigObserver.Domain.Configuration;
using ObsidianConfigObserver.Tests.Tools;

namespace ObsidianConfigObserver.Tests.Infrastructure.Converters;

public class ConfigurationConverterTests : UnitTests
{
  [Test]
  [TestCase("{}")]
  [TestCase("""{"vaults": {}}""")]
  public async Task Read_ShouldReturnEmptyConfiguration(string json)
  {
    await ExecuteInScope((services) =>
    {
      var options = services.GetService<IOptions<JsonSerializerOptions>>().Value;
      var configuration = JsonSerializer.Deserialize<Configuration>(json, options);

      configuration.Frame.Should().BeNull();
      configuration.OpenSchemes.Should().BeNull();
      configuration.Vaults.Should().BeEmpty();
        
      return Task.CompletedTask;
    });
  }
  
  [Test]
  public async Task Read_ShouldReturnEmptyConfigurationWithEmptySchemes_WhenJsonContainsOnlyEmptySchemes()
  {
    string json = """{"openSchemes": { }}""";
    
    await ExecuteInScope((services) =>
    {
      var options = services.GetService<IOptions<JsonSerializerOptions>>().Value;
      var configuration = JsonSerializer.Deserialize<Configuration>(json, options);

      configuration.Frame.Should().BeNull();
      configuration.OpenSchemes.Should().BeEmpty();
      configuration.Vaults.Should().BeEmpty();
        
      return Task.CompletedTask;
    });
  }
  
  [Test]
  public async Task Read_ShouldReturnConfigurationWithOneVaultAndOpenIsFalse_WhenJsonContainsOneVaultWithoutOpenProperty()
  {
    string json = @"{
          ""vaults"": {
            ""66fc760eea0e8435"": {
              ""path"": ""/path/obsidian-space-name"",
              ""ts"": 1739962716550
            }
          }
        }";

    await ExecuteInScope((services) =>
    {
      var options = services.GetService<IOptions<JsonSerializerOptions>>().Value;
      var configuration = JsonSerializer.Deserialize<Configuration>(json, options);
      
      configuration.Frame.Should().BeNull();
      configuration.OpenSchemes.Should().BeNull();
      
      configuration.Vaults.Should().HaveCount(1);
      configuration.Vaults.First().Id.Should().Be("66fc760eea0e8435");
      configuration.Vaults.First().Path.Should().Be("/path/obsidian-space-name");
      configuration.Vaults.First().Ts.Should().Be(1739962716550);
      configuration.Vaults.First().Open.Should().BeFalse();

      return Task.CompletedTask;
    });
  }
  
  [Test]
  public async Task Read_ShouldReturnConfigurationWithOneVaultAndOpenIsTrue_WhenJsonContainsOneVaultWithAllProperties()
  {
    string json = @"{
          ""vaults"": {
            ""66fc760eea0e8435"": {
              ""path"": ""/path/obsidian-space-name"",
              ""ts"": 1739962716550,
              ""open"": true
            }
          }
        }";

    await ExecuteInScope((services) =>
    {
      var options = services.GetService<IOptions<JsonSerializerOptions>>().Value;
      var configuration = JsonSerializer.Deserialize<Configuration>(json, options);
      
      configuration.Frame.Should().BeNull();
      configuration.OpenSchemes.Should().BeNull();
      
      configuration.Vaults.Should().HaveCount(1);
      configuration.Vaults.First().Id.Should().Be("66fc760eea0e8435");
      configuration.Vaults.First().Path.Should().Be("/path/obsidian-space-name");
      configuration.Vaults.First().Ts.Should().Be(1739962716550);
      configuration.Vaults.First().Open.Should().BeTrue();

      return Task.CompletedTask;
    });
  }
  
  [Test]
  public async Task Read_ShouldReturnConfigurationWithOnlyFrameFilled_WhenJsonContainsOnlyFrameProperty()
  {
    string json = """{"frame": "hidden"}""";

    await ExecuteInScope((services) =>
    {
      var options = services.GetService<IOptions<JsonSerializerOptions>>().Value;
      var configuration = JsonSerializer.Deserialize<Configuration>(json, options);
      
      configuration.Frame.Should().Be("hidden");
      configuration.OpenSchemes.Should().BeNull();
      configuration.Vaults.Should().BeEmpty();

      return Task.CompletedTask;
    });
  }

  [Test]
  public async Task Read_ShouldReturnConfigurationThatContainsOneValueInSchemes_WhenJsonContainsOneValueAtOpenSchemesProperty()
    {
      string json = """{"openSchemes": {"zoommtg": true}}""";
      
      await ExecuteInScope((services) =>
      {
        var options = services.GetService<IOptions<JsonSerializerOptions>>().Value;
        var configuration = JsonSerializer.Deserialize<Configuration>(json, options);
        
        configuration.Frame.Should().BeNull();
        configuration.Vaults.Should().BeEmpty();
        
        configuration.OpenSchemes.Should().HaveCount(1);
        configuration.OpenSchemes!["zoommtg"].Should().BeTrue();
        
        return Task.CompletedTask;
      });
    }
  
  [Test]
  public async Task Write_ShouldReturnJsonWithEmptyArrayOfVaults_WhenConfigurationIsEmpty()
  {
    Configuration configuration = new Configuration();
    
    await ExecuteInScope((services) =>
    {
      var options = services.GetService<IOptions<JsonSerializerOptions>>().Value;
      var json = JsonSerializer.Serialize(configuration, options);
      
      json.Should().Be("""{"vaults":{}}""");
      
      return Task.CompletedTask;
    });
  }
  
  [Test]
  public async Task Write_ShouldReturnJsonWithEmptyArrayOfVaultsAndFilledFrame_WhenConfigurationHasOnlyFrameProperty()
  {
    Configuration configuration = new Configuration()
    {
      Frame = "hidden"
    };
    
    await ExecuteInScope((services) =>
    {
      var options = services.GetService<IOptions<JsonSerializerOptions>>().Value;
      var json = JsonSerializer.Serialize(configuration, options);
      
      json.Should().Be("""{"vaults":{},"frame":"hidden"}""");
      
      return Task.CompletedTask;
    });
  }
  
  [Test]
  public async Task Write_ShouldReturnJsonWithEmptyArrayOfVaultsAndArrayOfSchemesWithOneItem_WhenConfigurationHasOnlyOneItemInSchemesProperty()
  {
    var configuration = new Configuration()
    {
      OpenSchemes = new Dictionary<string, bool>()
      {
        { "zoommtg", true }
      }
    };
    
    await ExecuteInScope((services) =>
    {
      var options = services.GetService<IOptions<JsonSerializerOptions>>().Value;
      var json = JsonSerializer.Serialize(configuration, options);
      
      json.Should().Be("""{"vaults":{},"openSchemes":{"zoommtg":true}}""");
      
      return Task.CompletedTask;
    });
  }
  
  [Test]
  public async Task Write_ShouldReturnJsonWithOneItemInArrayOfVaultsAndVaultShouldbeFilledWithoutOpenProperty()
  {
    var vault = new Vault("abcd1234", "/path/obsidian-space-name", 1739962716550);
    var configuration = new Configuration([vault]);
    
    await ExecuteInScope((services) =>
    {
      var options = services.GetService<IOptions<JsonSerializerOptions>>().Value;
      var json = JsonSerializer.Serialize(configuration, options);
      
      json.Should().Be("""{"vaults":{"abcd1234":{"path":"/path/obsidian-space-name","ts":1739962716550}}}""");
      
      return Task.CompletedTask;
    });
  }
  
  [Test]
  public async Task Write_ShouldReturnJsonWithOneItemInArrayOfVaultsAndVaultShouldBeFilledAllProperties()
  {
    var vault = new Vault("abcd1234", "/path/obsidian-space-name", 1739962716550)
    {
      Open = true
    };
    var configuration = new Configuration([vault]);
    
    await ExecuteInScope((services) =>
    {
      var options = services.GetService<IOptions<JsonSerializerOptions>>().Value;
      var json = JsonSerializer.Serialize(configuration, options);
      
      json.Should().Be("""{"vaults":{"abcd1234":{"path":"/path/obsidian-space-name","ts":1739962716550,"open":true}}}""");
      
      return Task.CompletedTask;
    });
  }
}