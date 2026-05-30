namespace ObsidianConfigObserver.Infrastructure.Extensions;

public static class DictionaryExtensions
{
    public static string ExtractAndRemove(this Dictionary<string, string> dict, string key)
        => !dict.Remove(key, out var result)
            ? throw new KeyNotFoundException($"Missing key '{key}'")
            : result;
    
    public static string GetRequired(this Dictionary<string, string> dict, string key)
        => !dict.TryGetValue(key, out var result)
            ? throw new KeyNotFoundException($"Missing key '{key}'")
            : result;

    public static void AddPairs(this Dictionary<string, string> dict,
        IEnumerable<KeyValuePair<string, string>> pairs)
    {
        foreach (KeyValuePair<string, string> pair in pairs)
        {
            dict.Add(pair.Key, pair.Value);
        }
    }
}