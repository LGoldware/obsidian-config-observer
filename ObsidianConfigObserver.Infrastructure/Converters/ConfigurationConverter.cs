using System.Text.Json;
using System.Text.Json.Serialization;
using ObsidianConfigObserver.Domain.Configuration;

namespace ObsidianConfigObserver.Infrastructure.Converters;

public class ConfigurationConverter : JsonConverter<Configuration>
{
    public override Configuration Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
        {
            throw new JsonException();
        }
        
        List<Vault> vaults = [];
        string? frame = null;
        Dictionary<string, bool>? schemes = null;
        
        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.EndObject)
            {
                return new Configuration(vaults)
                {
                    Frame = frame,
                    OpenSchemes = schemes
                };
            }

            if (reader.TokenType != JsonTokenType.PropertyName)
            {
                throw new JsonException();
            }
        
            var propertyName = reader.GetString();
            reader.Read();
        
            switch (propertyName)
            {
                case "vaults":
                {
                    while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
                    {
                        string key = reader.GetString()!;
                        reader.Read();
                        
                        VaultDto? vaultDto = JsonSerializer.Deserialize<VaultDto>(ref reader, options);
                        if(vaultDto == null)
                            throw new JsonException();
                        vaults.Add(new Vault(key, vaultDto.Path, vaultDto.Ts){Open = vaultDto.Open});
                    }
                    break;
                }
                case "frame":
                    frame = reader.GetString();
                    break;
                case "openSchemes":
                    schemes = JsonSerializer.Deserialize<Dictionary<string, bool>>(ref reader, options);
                    break;
                default:
                    throw new JsonException();
            }
        }
        
        throw new JsonException();
    }

    public override void Write(Utf8JsonWriter writer, Configuration value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        
        writer.WritePropertyName("vaults");
        writer.WriteStartObject();
        foreach (var vault in value.Vaults)
        {
            writer.WritePropertyName(vault.Id);
            VaultDto vaultDto = new VaultDto()
            {
                Path = vault.Path,
                Ts = vault.Ts,
                Open = vault.Open
            };
            JsonSerializer.Serialize(writer, vaultDto, options);
        }
        writer.WriteEndObject();
        
        if (value.Frame is not null)
        {
            writer.WriteString("frame", value.Frame);
        }
        
        if(value.OpenSchemes is not null)
        {
            writer.WritePropertyName("openSchemes");
            // writer.WriteStartObject();
            JsonSerializer.Serialize(writer, value.OpenSchemes, options);
            // writer.WriteEndObject();
        }
        
        writer.WriteEndObject();
    }

    private record VaultDto
    {
        [JsonPropertyName("path")]
        public string Path { get; init; } = string.Empty;
        
        [JsonPropertyName("ts")]
        public long Ts { get; init; }
        
        [JsonPropertyName("open")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
        public bool Open { get; init; }
    }
}