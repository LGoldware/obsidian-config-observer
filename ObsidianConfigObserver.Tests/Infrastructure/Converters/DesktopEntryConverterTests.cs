using FluentAssertions;
using NSubstitute.ExceptionExtensions;
using ObsidianConfigObserver.Domain.DesktopEntry;
using ObsidianConfigObserver.Infrastructure.Converters;
using ObsidianConfigObserver.Tests.Tools;

namespace ObsidianConfigObserver.Tests.Infrastructure.Converters;

public class DesktopEntryConverterTests : UnitTests
{
    private DesktopEntryConverter converter;

    [SetUp]
    public void Setup()
    {
        converter = new DesktopEntryConverter();
    }

    [Test]
    public void Deserialize_ShouldReturnDesktopEntryWithEmptyExtraAndEmptyActions()
    {
        string[] lines =
        [
            "[Desktop Entry]",
            "Name=MyApp",
            "Type=Application",
            "Exec=/usr/bin/myapp"
        ];

        DesktopEntry entry = converter.Deserialize(lines);

        entry.Name.Should().Be("MyApp");
        entry.Type.Should().Be("Application");
        entry.Exec.Should().Be("/usr/bin/myapp");
        entry.Extra.Should().BeEmpty();
        entry.Actions.Should().BeEmpty();
    }

    [Test]
    public void Deserialize_ShouldReturnDesktopEntryWithCorrectExtraAndEmptyActions()
    {
        string[] lines =
        [
            "[Desktop Entry]",
            "Name=MyApp",
            "Type=Application",
            "Exec=/usr/bin/myapp",
            "Comment=Some text",
            "Terminal=false"
        ];

        DesktopEntry entry = converter.Deserialize(lines);

        entry.Extra.Should().ContainKey("Comment");
        entry.Extra["Comment"].Should().Be("Some text");
        entry.Extra.Should().ContainKey("Terminal");
        entry.Extra["Terminal"].Should().Be("false");
    }

    [Test]
    public void Deserialize_ShouldReturnDesktopEntryWithoutActionsKeyAtExtra()
    {
        string[] lines =
        [
            "[Desktop Entry]",
            "Name=MyApp",
            "Type=Application",
            "Exec=/usr/bin/myapp",
            "Actions=Open;Edit;",

            "[Desktop Action Open]",
            "Name=Open File",
            "Exec=/usr/bin/myapp --open",

            "[Desktop Action Edit]",
            "Name=Edit File",
            "Exec=/usr/bin/myapp --edit"
        ];

        DesktopEntry entry = converter.Deserialize(lines);
        entry.Extra.Should().NotContainKey("Actions");
        entry.Extra.Should().BeEmpty();
        entry.Actions.Count.Should().Be(2);

        var open = entry.Actions.First(a => a.Id == "Open");
        open.Name.Should().Be("Open File");
        open.Exec.Should().Be("/usr/bin/myapp --open");

        var edit = entry.Actions.First(a => a.Id == "Edit");
        edit.Name.Should().Be("Edit File");
        edit.Exec.Should().Be("/usr/bin/myapp --edit");
    }

    [Test]
    public void Deserialize_ShouldThrowKeyNotFoundException_WhenRootSectionMissing()
    {
        string[] lines =
        [
            "[Section]",
            "Key=Value",
        ];

        Action act = () => converter.Deserialize(lines);
        act.Should().Throw<KeyNotFoundException>();
    }

    [Test]
    public void Serialize_ShouldReturnDesktopEntryFileContentWithoutActionsAndExtraFields()
    {
        var expected = @"[Desktop Entry]
Name=MyApp
Type=Application
Exec=/usr/bin/myapp
";

        DesktopEntry entry = new DesktopEntry()
        {
            Name = "MyApp",
            Type = "Application",
            Exec = "/usr/bin/myapp",
        };

        var result = converter.Serialize(entry);
        result.Should().Be(expected);
    }

    [Test]
    public void Serialize_ShouldReturnDesktopEntryFileContentWithExtraFieldsAndWithoutActions()
    {
        var expected = @"[Desktop Entry]
Name=MyApp
Type=Application
Exec=/usr/bin/myapp
Terminal=false
";

        DesktopEntry entry = new DesktopEntry()
        {
            Name = "MyApp",
            Type = "Application",
            Exec = "/usr/bin/myapp",
            Extra = { ["Terminal"] = "false" }
        };

        var result = converter.Serialize(entry);
        result.Should().Be(expected);
    }

    [Test]
    public void Serialize_ShouldReturnDesktopEntryFileContentWithActions()
    {
        var expected = @"[Desktop Entry]
Name=MyApp
Type=Application
Exec=/usr/bin/myapp
Actions=abcd1234;

[Desktop Action abcd1234]
Name=Custom action
Exec=/usr/bin/myapp --abcd1234
";

        DesktopEntry entry = new()
        {
            Name = "MyApp",
            Type = "Application",
            Exec = "/usr/bin/myapp",
            Actions =
            {
                new DesktopEntryAction()
                {
                    Id = "abcd1234",
                    Name = "Custom action",
                    Exec =  "/usr/bin/myapp --abcd1234",
                }
            }
        };

        var result = converter.Serialize(entry);
        result.Should().Be(expected);
    }
}