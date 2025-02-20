namespace ObsidianConfigObserver.Application.Data;

public interface IDesktopEntryUpdaterService
{
    public Task UpdateAsync(IEnumerable<ObsidianConfigObserver.Domain.Configuration.Vault> vaults);
}