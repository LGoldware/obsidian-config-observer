using ObsidianConfigObserver.Domain.Helpers;

namespace ObsidianConfigObserver.Domain.Configuration;

/// <summary>
/// Structure of the Obsidian's configuration file
/// </summary>
public class Configuration()
{
    /// <summary>
    /// List of spaces that obsidian knows
    /// </summary>
    public IEnumerable<Vault> Vaults { get; } = [];

    /// <summary>
    /// Determines the styling of the title bar of Obsidian windows<br/>
    /// You can find this option at "Settings" -> "Appearance" -> "Advanced" -> "Window frame style"
    /// </summary>
    public string? Frame { get; set; }

    /// <summary>
    /// List of schemes that were approved by user
    /// </summary>
    public Dictionary<string, bool>? OpenSchemes { get; set; }

    public Configuration(IEnumerable<Vault> vaults) : this()
    {
        Vaults = vaults;
    }

    public bool Equals(Configuration? other)
    {
        if (other is null)
        {
            return false;
        }

        return Vaults.Equals(other.Vaults) && Frame == other.Frame &&
               OpenSchemes is null ? other.OpenSchemes is null : other.OpenSchemes is not null &&
                                                                 OpenSchemes!.Equals(other.OpenSchemes) &&
                                                                 OpenSchemes.DeepEquals(other.OpenSchemes);
    }

    public override bool Equals(object? obj) => Equals(obj as Configuration);

    public override int GetHashCode()
    {
        return HashCode.Combine(Vaults);
    }
}