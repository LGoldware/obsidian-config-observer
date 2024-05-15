using System.Text;
using ObsidianConfigWatcherService.Helpers.Interfaces;
using ObsidianConfigWatcherService.Models;

namespace ObsidianConfigWatcherService.Helpers;

internal class LinuxDesktopEntryActionsUpdater : IDesktopEntryActionsUpdater
{
    private const string FileName = "obsidian.desktop";
    private const string ApplicationDirectoryName = "applications"; 
    
    private static readonly string DesktopEntryParamsRaw;
    private static readonly string UserObsidianDesktopEntryFilePath;

    static LinuxDesktopEntryActionsUpdater()
    {
        UserObsidianDesktopEntryFilePath =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                ApplicationDirectoryName, FileName);
        var shareObsidianDesktopEntryFilePath =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                ApplicationDirectoryName, FileName);
        
        DesktopEntryParamsRaw = File.ReadAllText(shareObsidianDesktopEntryFilePath);
    }

    public void UpdateActions(ObsidianConfigModel config)
    {
        var actions = new Dictionary<string, StringBuilder>(GetActions(config));
        
        var builder = new StringBuilder();
        builder.Append(DesktopEntryParamsRaw);

        var actionsParamValue = string.Join(';', actions.Keys.ToArray());
        builder.AppendLine($"Actions={actionsParamValue};");

        foreach (var desktopAction in actions.Values)
            builder.Append(desktopAction);

        File.WriteAllText(UserObsidianDesktopEntryFilePath, builder.ToString());
    }
    
    private IEnumerable<KeyValuePair<string, StringBuilder>> GetActions(ObsidianConfigModel config)
    {
        foreach(var space in config.Vaults)
        {
            var builder = new StringBuilder();
            
            var id = space.Key;
            var actionName = $"open-{id}";
            var name = space.Value.Path.Split("/").Last();
            
            builder.AppendLine();
            builder.AppendLine($"[Desktop Action {actionName}]");
            builder.AppendLine($"Name=Open \"{name}\"");
            builder.AppendLine($"Exec=xdg-open obsidian://open?vault={id}");

            yield return new KeyValuePair<string, StringBuilder>(actionName, builder);
        }
    }
}