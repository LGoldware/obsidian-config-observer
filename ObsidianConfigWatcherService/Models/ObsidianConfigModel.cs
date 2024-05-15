using System.Text.Json.Serialization;

namespace ObsidianConfigWatcherService.Models;

public class ObsidianConfigModel
{
    [JsonPropertyName("vaults")]
    public Dictionary<string, ObsidianVaultModel> Vaults { get; set; }
    
    [JsonPropertyName("frame")]
    public string Frame { get; set; }

    [JsonPropertyName("openSchemes")]
    public Dictionary<string, bool> OpenSchemes { get; set; }
}