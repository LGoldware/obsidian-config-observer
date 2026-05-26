using FluentAssertions;
using ObsidianConfigObserver.Tests.Tools;

namespace ObsidianConfigObserver.Tests.Domain.DesktopEntry;

public class DesktopEntryTests : UnitTests
{
    [Test]
    public void Constructor_ShouldContainDefaultValues()
    {
        ObsidianConfigObserver.Domain.DesktopEntry.DesktopEntry entry = new()
        {
            Name = string.Empty,
            Type = string.Empty,
            Exec = string.Empty,
        };
        
        entry.Name.Should().BeEmpty();
        entry.Type.Should().BeEmpty();
        entry.Exec.Should().BeEmpty();
        entry.Extra.Should().BeEmpty();
        entry.Actions.Should().BeEmpty();
    }
}