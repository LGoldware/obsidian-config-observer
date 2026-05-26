using FluentAssertions;
using ObsidianConfigObserver.Infrastructure.Extensions;
using ObsidianConfigObserver.Tests.Tools;

namespace ObsidianConfigObserver.Tests.Infrastructure.Extensions;

public class DictionaryExtensionsTests : UnitTests
{
    [Test]
    public void ExtractAndRemove_ShouldThrowKeyNotFoundException_WhenKeyNotFound()
    {
        Dictionary<string, string> dict = [];

        Action act = () => dict.ExtractAndRemove("key");
        act.Should().Throw<KeyNotFoundException>();
    }
    
    [Test]
    public void ExtractAndRemove_ShouldRemoveAndReturnDeletedElement_WhenKeyFound()
    {
        Dictionary<string, string> dict = new()
        {
            ["key1"] = "value1",
            ["key2"] = "value2",
        };
        
        var result =  dict.ExtractAndRemove("key2");
        result.Should().Be("value2");
        
        dict.Count.Should().Be(1);
        dict.Should().ContainKey("key1");
    }
    
    [Test]
    public void GetRequired_ShouldThrowKeyNotFoundException_WhenKeyNotFound()
    {
        Dictionary<string, string> dict = [];
        
        Action act = () => dict.GetRequired("key1");
        act.Should().Throw<KeyNotFoundException>();
    }
    
    [Test]
    public void GetRequired_ShouldReturnValue_WhenKeyExist()
    {
        Dictionary<string, string> dict = new(){
            ["key1"] = "value1",
        };
        
        var result = dict.GetRequired("key1");
        result.Should().Be("value1");
    }

    [Test]
    public void AddPairs_ShouldAddAllPairs()
    {
        Dictionary<string, string> dict = new(){
            ["key1"] = "value1",
        };
        IEnumerable<KeyValuePair<string, string>> array = [
            new KeyValuePair<string, string>("key2", "value2"),
            new KeyValuePair<string, string>("key3", "value3")
        ];
        
        dict.AddPairs(array);
        dict.Count.Should().Be(3);
    }
}