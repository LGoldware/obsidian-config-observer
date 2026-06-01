using System.Text;
using System.Text.RegularExpressions;
using ObsidianConfigObserver.Domain.DesktopEntry;
using ObsidianConfigObserver.Infrastructure.Extensions;

namespace ObsidianConfigObserver.Infrastructure.Converters;

public interface IIniConverter<T>
{
    T Deserialize(string[] lines);
    string Serialize(T entry);
}

public class DesktopEntryConverter : IIniConverter<DesktopEntry>
{
    private const string RootSection = "Desktop Entry";

    private readonly Regex sectionRegex = new(@"(?<=\[)(?<SectionName>[^\]]+)(?=\])");
    private readonly Regex keyValueRegex = new(@"(?<Key>[^=]+)=(?<Value>.+)");
    private readonly Regex actionSectionRegex = new(@"(?<=Desktop Action )(?<Id>[^\]]+)(?=)");

    public DesktopEntry Deserialize(string[] lines)
    {
        Dictionary<string, Dictionary<string, string>> content = [];
        string currentSectionName = string.Empty;

        foreach (string line in lines)
        {
            Match m = sectionRegex.Match(line);
            if (m.Success)
            {
                currentSectionName = m.Groups["SectionName"].Value;
            }
            else
            {
                m = keyValueRegex.Match(line);
                if (m.Success)
                {
                    string key = m.Groups["Key"].Value;
                    string value = m.Groups["Value"].Value;

                    if (!content.TryGetValue(currentSectionName, out var sectionDictionary))
                    {
                        sectionDictionary = new Dictionary<string, string>();
                    }

                    if (key == "Actions")
                    {
                        continue;
                    }
                    
                    sectionDictionary[key] = value;
                    content[currentSectionName] = sectionDictionary;
                }
            }
        }

        if(!content.TryGetValue(RootSection, out var root))
        {
            throw new KeyNotFoundException("Missing [Desktop Entry] section");
        }
        
        DesktopEntry result = new()
        {
            Name = root.ExtractAndRemove("Name"),
            Type = root.ExtractAndRemove("Type"),
            Exec = root.ExtractAndRemove("Exec"),
        };
        result.Extra.AddPairs(root);

        foreach (string section in content.Keys)
        {
            Match m = actionSectionRegex.Match(section);
            if (m.Success)
            {
                DesktopEntryAction action = new()
                {
                    Id = m.Groups["Id"].Value,
                    Name = content[section].GetRequired("Name"),
                    Exec = content[section].GetRequired("Exec"),
                };

                result.Actions.Add(action);
            }
        }

        return result;
    }

    public string Serialize(DesktopEntry entry)
    {
        StringBuilder builder = new();
        
        builder.AppendLine($"[{RootSection}]");
        builder.AppendLine($"Name={entry.Name}");
        builder.AppendLine($"Type={entry.Type}");
        builder.AppendLine($"Exec={entry.Exec}");
        
        foreach (KeyValuePair<string, string> pair in entry.Extra)
        {
            builder.AppendLine($"{pair.Key}={pair.Value}");
        }

        if (entry.Actions.Count > 0)
        {
            string actions = string.Join(';', entry.Actions.Select(x => x.Id));
            builder.AppendLine($"Actions={actions};");

            foreach (DesktopEntryAction action in entry.Actions)
            {
                builder.AppendLine();
                builder.AppendLine($"[Desktop Action {action.Id}]");
                builder.AppendLine($"Name={action.Name}");
                builder.AppendLine($"Exec={action.Exec}");
            }
        }
        
        return builder.ToString();
    }
}