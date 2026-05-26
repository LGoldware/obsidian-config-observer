using System.Text;
using Microsoft.Extensions.DependencyInjection;
using ObsidianConfigObserver.Application.Data;
using ObsidianConfigObserver.Infrastructure.Helpers;
using Scrutor;

namespace ObsidianConfigObserver.Infrastructure.Services;

[ServiceDescriptor(typeof(IDesktopEntryUpdaterService), ServiceLifetime.Transient)]
internal class DesktopEntryUpdaterService(PathCollectionHelper pathCollection) : IDesktopEntryUpdaterService
{
    public async Task UpdateAsync(IEnumerable<Domain.Configuration.Vault> vaults)
    {
        var baseTemplate = await File.ReadAllTextAsync(pathCollection.CommonDesktopEntryFilePath)
            .ConfigureAwait(false);
        var normalisedBaseTemplate = baseTemplate.Trim(); 
        
        var builder = new StringBuilder();
        builder.AppendLine(normalisedBaseTemplate);
        
        var actions = string.Join(';', vaults.Select(x => $"open-{x.Id}"));
        builder.AppendLine($"Actions={actions};");

        foreach (var vault in vaults)
        {
            builder.AppendLine();
            builder.AppendLine($"[Desktop Action open-{vault.Id}]");
            builder.AppendLine($"Name=Open \"{vault.Path.Split("/").Last()}\"");
            builder.AppendLine($"Exec=xdg-open obsidian://open?vault={vault.Id}");
        }
        
        Directory.CreateDirectory(Path.GetDirectoryName(pathCollection.UserDesktopEntryFilePath)!);
        
        await File.WriteAllTextAsync(pathCollection.UserDesktopEntryFilePath, builder.ToString())
            .ConfigureAwait(false);
    }
}