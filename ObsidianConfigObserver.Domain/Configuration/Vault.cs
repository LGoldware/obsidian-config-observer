namespace ObsidianConfigObserver.Domain.Configuration;

/// <summary>
/// Information about any vault in Obsidian
/// </summary>
public class Vault(string id, string path, long ts)
{
    /// <summary>
    /// Unique identifier of vault 
    /// </summary>
    public string Id { get; } = id;
    
    /// <summary>
    /// Directory path of vault
    /// </summary>
    public string Path { get; } = path;

    /// <summary>
    /// Property describes when you opened this vault for the last time<br/>
    /// Value is specified in Unix time
    /// </summary>
    public long Ts { get; } = ts;

    /// <summary>
    /// Property describes that this vault is open now and this one will open in the next time when Obsidian's process starts
    /// </summary>
    public bool Open { get; set; }

    public bool Equals(Vault? other) => other is not null && Id == other.Id && Path == other.Path && Ts == other.Ts &&
                                        Open == other.Open;

    public override bool Equals(object? obj) => Equals(obj as Vault);

    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Path, Ts);
    }
}