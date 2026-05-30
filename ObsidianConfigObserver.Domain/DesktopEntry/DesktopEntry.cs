namespace ObsidianConfigObserver.Domain.DesktopEntry;

public class DesktopEntry
{
    public required string Name { get; set; }
    public required string Type { get; set; }
    public required string Exec { get; set; }
    public Dictionary<string, string> Extra { get; } = [];

    public List<DesktopEntryAction> Actions { get; } = [];
}