using System.Text.Json.Serialization;

namespace ObsidianConfigWatcherService.Models;

/// <summary>
/// Structure of the Obsidian's configuration file
/// </summary>
public class ObsidianConfigModel
{
    /// <summary>
    /// List of spaces that obsidian know
    /// </summary>
    [JsonPropertyName("vaults")]
    public Dictionary<string, ObsidianVaultModel> Vaults { get; set; }

    /// <summary>
    /// Determines the styling of the title bar of Obsidian windows<br/>
    /// You can find this option at "Settings" -> "Appearance" -> "Advanced" -> "Window frame style"<br/>
    /// Default property is "hidden"
    /// </summary>
    [JsonPropertyName("frame")]
    public string Frame { get; set; }

    /// <summary>
    /// List of schemes that were approved by user
    /// </summary>
    [JsonPropertyName("openSchemes")]
    public Dictionary<string, bool> OpenSchemes { get; set; }
}