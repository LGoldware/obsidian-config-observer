using FluentAssertions;
using ObsidianConfigObserver.Tests.Tools;

namespace ObsidianConfigObserver.Tests.Domain.DesktopEntry;

public class DesktopEntryActionTests : UnitTests
{
    [Test]
    public void Constructor_ShouldContainDefaultValues()
    {
        ObsidianConfigObserver.Domain.DesktopEntry.DesktopEntryAction entry = new()
        {
            Id = string.Empty,
            Name = string.Empty,
            Exec = string.Empty,
        };

        entry.Id.Should().BeEmpty();
        entry.Name.Should().BeEmpty();
        entry.Exec.Should().BeEmpty();
    }
}