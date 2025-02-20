using FluentAssertions;
using ObsidianConfigObserver.Domain.Configuration;
using ObsidianConfigObserver.Tests.Tools;

namespace ObsidianConfigObserver.Tests.Domain.Entities;

public class VaultTests : UnitTests
{
    [Test]
    public void Constructor_ShouldContainDefaultValues()
    {
        var id = "abcd1234";
        var path = string.Empty;
        var ts = 0;
        var open = false;
        
        Vault vault = new(id,path, ts)
        {
            Open = open
        };
        
        vault.Id.Should().Be(id);
        vault.Path.Should().Be(path);
        vault.Ts.Should().Be(ts);
        vault.Open.Should().Be(open);
    }

    [Test]
    public void Equals_ShouldReturnTrue_WhenOtherIsTheSame()
    {
        Vault vault1 = new("abcd1234",string.Empty, default);
        var result = vault1.Equals(vault1);
        result.Should().BeTrue();
    }

    [Test]
    public void Equals_ShouldReturnFalse_WhenOtherIsNull()
    {
        Vault vault1 = new("abcd1234",string.Empty, default);
        var result = vault1.Equals(null);
        result.Should().BeFalse();
    }

    [Test]
    public void Equals_ShouldReturnFalse_WhenOtherHasDifferentPath()
    {
        Vault vault1 = new("abcd1234","path1", default);
        Vault vault2 = new("abcd1234","path2", default);
        
        var result = vault1.Equals(vault2);
        result.Should().BeFalse();
    }
    
    [Test]
    public void Equals_ShouldReturnFalse_WhenOtherHasDifferentTs()
    {
        Vault vault1 = new("abcd1234",string.Empty, long.MinValue);
        Vault vault2 = new("abcd1234",string.Empty, long.MaxValue);
        
        var result = vault1.Equals(vault2);
        result.Should().BeFalse();
    }
    
    [Test]
    public void Equals_ShouldReturnFalse_WhenOtherHasDifferentOpen()
    {
        Vault vault1 = new("abcd1234",string.Empty, default)
        {
            Open = true
        };
        Vault vault2 = new("abcd1234",string.Empty, default)
        {
            Open = false
        };
        
        var result = vault1.Equals(vault2);
        result.Should().BeFalse();
    }
}