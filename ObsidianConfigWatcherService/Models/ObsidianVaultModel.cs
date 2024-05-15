using System.Text.Json.Serialization;

namespace ObsidianConfigWatcherService.Models;

public class ObsidianVaultModel
{
    [JsonPropertyName("path")]
    public string Path { get; set; }
    
    [JsonPropertyName("ts")]
    public long Ts { get; set; }
    
    [JsonPropertyName("open")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool Open { get; set; }
}