using System.Text.Json.Serialization;

namespace ObsidianConfigWatcherService.Models;

/// <summary>
/// Structure that describes information about any vault in Obsidian
/// </summary>
public class ObsidianVaultModel
{
    /// <summary>
    /// Directory path of vault
    /// </summary>
    [JsonPropertyName("path")]
    public string Path { get; set; }
    
    /// <summary>
    /// Property describes when you opened this vault for the first time<br/>
    /// Value is specified in Unix time
    /// </summary>
    [JsonPropertyName("ts")]
    public long Ts { get; set; }
    
    /// <summary>
    /// Property describes that this vault is open now and it will open when Obsidian's process starts
    /// </summary>
    [JsonPropertyName("open")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Open { get; set; }
}