using FluentAssertions;
using ObsidianConfigObserver.Domain.Configuration;
using ObsidianConfigObserver.Domain.Helpers;
using ObsidianConfigObserver.Tests.Tools;

namespace ObsidianConfigObserver.Tests.Domain;

public class DictionaryHelperTests : UnitTests
{
    [Test]
    public void DeepEquals_ShouldReturnTrue_WhenDictionariesContainSameKeysAndValues()
    {
        Dictionary<string, string> dictionary1 = new()
        {
            { "key1", "value1" },
            { "key2", "value2" },
        };
        Dictionary<string, string> dictionary2 = new()
        {
            { "key1", "value1" },
            { "key2", "value2" },
        };
        
        var result = dictionary1.DeepEquals(dictionary2);
        result.Should().BeTrue();
    }
    
    [Test]
    public void DeepEquals_ShouldReturnFalse_WhenOtherDictionaryContainLessKeyPairs()
    {
        Dictionary<string, string> dictionary1 = new()
        {
            { "key1", "value1" },
            { "key2", "value2" },
        };
        Dictionary<string, string> dictionary2 = new()
        {
            { "key1", "value1" }
        };
        
        var result = dictionary1.DeepEquals(dictionary2);
        result.Should().BeFalse();
    }
    
    [Test]
    public void DeepEquals_ShouldReturnTrue_WhenOtherDictionaryContainLessKeyPairs()
    {
        Dictionary<string, string> dictionary1 = new()
        {
            { "key1", "value1" },
            { "key2", "value2" },
        };
        Dictionary<string, string> dictionary2 = new()
        {
            { "key1", "value1" }
        };
        
        var result = dictionary1.DeepEquals(dictionary2);
        result.Should().BeFalse();
    }
    
    [Test]
    public void DeepEquals_ShouldReturnTrue_WhenOtherDictionaryContainSameKeyPairsButDifferentOrder()
    {
        Dictionary<string, Vault> dictionary1 = new()
        {
            { "key1", new Vault("abcd1234", string.Empty, default) },
            { "key2", new Vault("abcd4321", string.Empty, default) },
        };
        Dictionary<string, Vault> dictionary2 = new()
        {
            { "key2", new Vault("abcd4321", string.Empty, default) },
            { "key1", new Vault("abcd1234", string.Empty, default) },
        };
        
        var result = dictionary1.DeepEquals(dictionary2);
        result.Should().BeTrue();
    }
    
    [Test]
    public void DeepEquals_ShouldReturnFalse_WhenOtherDictionaryContainsSameCountOfKeyPairsButOneOfKeyIsDifferent()
    {
        Dictionary<string, Vault> dictionary1 = new()
        {
            { "key1", new Vault("abcd1234", string.Empty, default) },
            { "key2", new Vault("abcd4321", string.Empty, default) },
        };
        Dictionary<string, Vault> dictionary2 = new()
        {
            { "key2", new Vault("abcd4321", string.Empty, default) },
            { "key3", new Vault("abcd1234", string.Empty, default) },
        };
        
        var result = dictionary1.DeepEquals(dictionary2);
        result.Should().BeFalse();
    }
    
    [Test]
    public void DeepEquals_ShouldReturnFalse_WhenOtherDictionaryContainKeyPairWithNullValue()
    {
        Dictionary<string, Vault> dictionary1 = new()
        {
            { "key1", new Vault("abcd1234", string.Empty, default) },
            { "key2", new Vault("abcd4321", string.Empty, default) },
        };
        Dictionary<string, Vault> dictionary2 = new()
        {
            { "key1", new Vault("abcd1234", string.Empty, default) },
            { "key2", null },
        };
        
        var result = dictionary1.DeepEquals(dictionary2);
        result.Should().BeFalse();
    }
}