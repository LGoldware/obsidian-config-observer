using ObsidianConfigWatcherService.Helpers.Interfaces;
using ObsidianConfigWatcherService.Helpers;
using ObsidianConfigWatcherService.Models;
using ObsidianConfigWatcherService.Enums;

namespace ObsidianConfigWatcherService.Tests;

public class ConfigurationKeeperTests
{
    private IConfigurationKeeper _keeper;
    private static readonly ObsidianConfigModel _configuration;

    static ConfigurationKeeperTests()
    {
        _configuration = new(){
          Vaults = new(){
            {"66fc760eea0e8435", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-1", Ts = 1708891862754}},
            {"38b90b64a2f6336f", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-2", Ts = 1710833444495}},
            {"9a6168d1cbd7ad74", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-3", Ts = 1688071679236}}
          }
        };
    }

    [SetUp]
    public void Setup()
    {
        _keeper = new ConfigurationKeeper();
        _keeper.SetConfiguration(_configuration);
    }

    [Test]
    public void GetReasonToUpdate_OpenParamAdded_OpenPropertyExistExpected()
    {
        var expected = ReasonToUpdate.OpenPropertyExist;

        var newConfiguration = new ObsidianConfigModel(){
          Vaults = new(){
            {"66fc760eea0e8435", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-1", Ts = 1708891862754, Open = true}},
            {"38b90b64a2f6336f", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-2", Ts = 1710833444495}},
            {"9a6168d1cbd7ad74", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-3", Ts = 1688071679236}}
          },
        };

        var actual = _keeper.GetReasonToUpdate(newConfiguration);

        Assert.That(actual, Is.EqualTo(expected));
    }

    [Test]
    public void GetReasonToUpdate_TwoOpenParamsAdded_OpenPropertyExistExpected()
    {
        var expected = ReasonToUpdate.OpenPropertyExist;

        var newConfiguration = new ObsidianConfigModel(){
          Vaults = new(){
            {"66fc760eea0e8435", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-1", Ts = 1708891862754, Open = true}},
            {"38b90b64a2f6336f", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-2", Ts = 1710833444495}},
            {"9a6168d1cbd7ad74", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-3", Ts = 1688071679236, Open = true}}
          },
        };

        var actual = _keeper.GetReasonToUpdate(newConfiguration);

        Assert.That(actual, Is.EqualTo(expected));
    }

    [Test]
    public void GetReasonToUpdate_OneOfTsPropertyChanged_NoReasonExpected()
    {
        var expected = ReasonToUpdate.NoReason;

        var newConfiguration = new ObsidianConfigModel(){
          Vaults = new(){
            {"66fc760eea0e8435", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-1", Ts = 1000000000000}},
            {"38b90b64a2f6336f", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-2", Ts = 1710833444495}},
            {"9a6168d1cbd7ad74", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-3", Ts = 1688071679236}}
          },
        };

        var actual = _keeper.GetReasonToUpdate(newConfiguration);

        Assert.That(actual, Is.EqualTo(expected));
    }

    [Test]
    public void GetReasonToUpdate_CountOfVaultsIsLess_ChangedCountOfVaultsExpected()
    {
        var expected = ReasonToUpdate.ChangedCountOfVaults;

        var newConfiguration = new ObsidianConfigModel(){
          Vaults = new(){
            {"66fc760eea0e8435", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-1", Ts = 1708891862754}},
            {"38b90b64a2f6336f", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-2", Ts = 1710833444495}}
          },
        };

        var actual = _keeper.GetReasonToUpdate(newConfiguration);

        Assert.That(actual, Is.EqualTo(expected));
    }

        [Test]
    public void GetReasonToUpdate_CountOfVaultsIsMore_ChangedCountOfVaultsExpected()
    {
        var expected = ReasonToUpdate.ChangedCountOfVaults;

        var newConfiguration = new ObsidianConfigModel(){
          Vaults = new(){
            {"66fc760eea0e8435", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-1", Ts = 1708891862754}},
            {"38b90b64a2f6336f", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-2", Ts = 1710833444495}},
            {"9a6168d1cbd7ad74", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-3", Ts = 1688071679236}},
            {"1f322ba43358cd30", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-4", Ts = 1718071673322}}
          },
        };

        var actual = _keeper.GetReasonToUpdate(newConfiguration);

        Assert.That(actual, Is.EqualTo(expected));
    }

    [Test]
    public void GetReasonToUpdate_OneOpenSchemeAdded_NoReasonExpected()
    {
        var expected = ReasonToUpdate.NoReason;

        var newConfiguration = new ObsidianConfigModel(){
          Vaults = new(){
            {"66fc760eea0e8435", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-1", Ts = 1708891862754}},
            {"38b90b64a2f6336f", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-2", Ts = 1710833444495}},
            {"9a6168d1cbd7ad74", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-3", Ts = 1688071679236}}
          },
          OpenSchemes = new(){
            {"zoommtg" , true}
          }
        };

        var actual = _keeper.GetReasonToUpdate(newConfiguration);

        Assert.That(actual, Is.EqualTo(expected));
    }

    [Test]
    public void GetReasonToUpdate_FramePropertyChanged_NoReasonExpected()
    {
        var expected = ReasonToUpdate.NoReason;

        var newConfiguration = new ObsidianConfigModel(){
          Vaults = new(){
            {"66fc760eea0e8435", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-1", Ts = 1708891862754}},
            {"38b90b64a2f6336f", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-2", Ts = 1710833444495}},
            {"9a6168d1cbd7ad74", new ObsidianVaultModel(){ Path = "/home/username/spaces/test-space-3", Ts = 1688071679236}}
          },
          Frame = "native"
        };

        var actual = _keeper.GetReasonToUpdate(newConfiguration);

        Assert.That(actual, Is.EqualTo(expected));
    }
}