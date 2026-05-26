namespace ObsidianConfigObserver.Domain.Helpers;

public static class DictionaryHelper
{
    public static bool DeepEquals<TKey, TValue>(this Dictionary<TKey, TValue> current, Dictionary<TKey, TValue> other)
        where TKey : notnull
    {
        if (current.Count != other.Count)
        {
            return false;
        }

        return current.All(pair => other.TryGetValue(pair.Key, out TValue? value) 
                                 && EqualityComparer<TValue>.Default.Equals(pair.Value, value));
    }
}