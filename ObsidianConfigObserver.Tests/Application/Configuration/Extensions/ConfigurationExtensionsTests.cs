using FluentAssertions;
using ObsidianConfigObserver.Application.Configuration.Extensions;
using ObsidianConfigObserver.Application.Enums;
using ObsidianConfigObserver.Domain.Configuration;
using ObsidianConfigObserver.Tests.Tools;

namespace ObsidianConfigObserver.Tests.Application.Configuration.Extensions;

public class ConfigurationExtensionsTests : UnitTests
{
    [Test]
    public void GetTriggerToUpdate_ShouldReturnConfigurationMissing_WhenCurrentConfigIsNull()
    {
        ObsidianConfigObserver.Domain.Configuration.Configuration current = null;
        ObsidianConfigObserver.Domain.Configuration.Configuration loaded = new();

        var result = current.GetTriggerToUpdate(loaded);
        result.Should().Be(UpdateTrigger.ConfigurationMissing);
    }

    [Test]
    public void GetTriggerToUpdate_ShouldReturnNone_WhenCurrentConfigIsEqual()
    {
        ObsidianConfigObserver.Domain.Configuration.Configuration current = new();
        
        var result = current.GetTriggerToUpdate(current);
        result.Should().Be(UpdateTrigger.None);
    }
    
    [Test]
    public void GetTriggerToUpdate_ShouldReturnVaultsCountChanged_WhenLoadedConfigHasMoreVaultsThanCurrent()
    {
        ObsidianConfigObserver.Domain.Configuration.Configuration current = new([
            new Vault("abcd1234", "/path", 0)
        ]);
        ObsidianConfigObserver.Domain.Configuration.Configuration loaded = new([
            new Vault("abcd1234", "/path", 0),
            new Vault("1234abcd", "/other_path", 0)
        ]);

        var result = current.GetTriggerToUpdate(loaded);
        result.Should().Be(UpdateTrigger.VaultsCountChanged);
    }
    
    [Test]
    public void GetTriggerToUpdate_ShouldReturnVaultsCountChanged_WhenLoadedConfigHasLessVaultsThanCurrent()
    {
        ObsidianConfigObserver.Domain.Configuration.Configuration current = new([
            new Vault("abcd1234", "/path", 0),
            new Vault("1234abcd", "/other_path", 0)
        ]);
        ObsidianConfigObserver.Domain.Configuration.Configuration loaded = new([
            new Vault("abcd1234", "/path", 0)
        ]);

        var result = current.GetTriggerToUpdate(loaded);
        result.Should().Be(UpdateTrigger.VaultsCountChanged);
    }
    
    [Test]
    public void GetTriggerToUpdate_ShouldReturnTrackedPropertiesChanged_WhenLoadedConfigHasVaultWithOpenProperty()
    {
        ObsidianConfigObserver.Domain.Configuration.Configuration current = new([
            new Vault("abcd1234", "/path", 0)
        ]);
        ObsidianConfigObserver.Domain.Configuration.Configuration loaded = new([
            new Vault("abcd1234", "/path", 0)
            {
                Open = true
            }
        ]);

        var result = current.GetTriggerToUpdate(loaded);
        result.Should().Be(UpdateTrigger.TrackedPropertiesChanged);
    }

    [Test]
    public void GetTriggerToUpdate_ShouldReturnUntrackedPropertiesChanged_WhenLoadedConfigHasChangedUntrackedProperty()
    {
        ObsidianConfigObserver.Domain.Configuration.Configuration current = new([
            new Vault("abcd1234", "/path", 0)
        ]);
        ObsidianConfigObserver.Domain.Configuration.Configuration loaded = new([
            new Vault("abcd1234", "/path", 0)
        ])
        {
            Frame = "some_value"
        };

        var result = current.GetTriggerToUpdate(loaded);
        result.Should().Be(UpdateTrigger.UntrackedPropertiesChanged);
    }
}