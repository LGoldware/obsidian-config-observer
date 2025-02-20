using FluentAssertions;
using ObsidianConfigObserver.Domain.Configuration;
using ObsidianConfigObserver.Tests.Tools;

namespace ObsidianConfigObserver.Tests.Domain.Entities;

public class ConfigurationTests : UnitTests
{
    [Test]
    public void Constructor_ShouldContainDefaultValues()
    {
        Configuration configuration = new Configuration();

        configuration.Frame.Should().BeNull();
        configuration.OpenSchemes.Should().BeNull();
        configuration.Vaults.Should().BeEmpty();
    }

    [Test]
    public void Equals_ShouldReturnTrue_WhenOtherIsSameObject()
    {
        Configuration configuration = new();
        configuration.Equals(configuration).Should().BeTrue();
    }
    
    [Test]
    public void Equals_ShouldReturnFalse_WhenOtherIsNull()
    {
        Configuration configuration = new();
        configuration.Equals(null).Should().BeFalse();
    }

    [Test]
    public void Equals_ShouldReturnFalse_WhenOtherHasDifferentValue()
    {
        var vault1 = new Vault("abcd1234", "test_path", 0);
        var vault2 = new Vault("dcba4321", "test_path", 0);
        
        Configuration configuration1 = new([vault1]);
        Configuration configuration2 = new([vault2]);
        
        configuration1.Equals(configuration2).Should().BeFalse();
    }
}