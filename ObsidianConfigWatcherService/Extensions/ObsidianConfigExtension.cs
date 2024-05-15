using System.Text.Json;
using KellermanSoftware.CompareNetObjects;
using ObsidianConfigWatcherService.Models;

namespace ObsidianConfigWatcherService.Extensions;

internal static class ObsidianConfigExtension
{
    /// <summary>
    /// Get counts of spaces from configuration
    /// </summary>
    /// <param name="obj"></param>
    /// <returns>Count of spaces</returns>
    public static int CountSpaces(this ObsidianConfigModel obj)
    {
        return obj.Vaults.Count;
    }

    /// <summary>
    /// Have configuration a property "Open" with value is True?
    /// </summary>
    /// <param name="obj"></param>
    /// <returns></returns>
    public static bool ContainsOpenParamsIsTrue(this ObsidianConfigModel obj)
    {
        var result = obj.Vaults.Values.FirstOrDefault(x => x.Open);
        return result is not null;
    }
    
    /// <summary>
    /// Check for full compliance of configurations
    /// </summary>
    /// <param name="currentConfig">Current configuration</param>
    /// <param name="newConfig">New configuration</param>
    /// <returns>Returns True if objects are equals</returns>
    public static bool DeepCompareToEquals(this ObsidianConfigModel currentConfig, ObsidianConfigModel? newConfig)
    {
        var compareLogic = new CompareLogic();
        var result = compareLogic.Compare(currentConfig, newConfig);

        return result.AreEqual;
    }

    /// <summary>
    /// Set property Open to False for all spaces
    /// </summary>
    /// <param name="obj"></param>
    public static void SetOpenParamToFalse(this ObsidianConfigModel obj)
    {
        foreach (var space in obj.Vaults.Values)
        {
            space.Open = false;
        }
    }

    /// <summary>
    /// Serialize to JSON
    /// </summary>
    /// <param name="obj"></param>
    /// <returns>Current object as JSON</returns>
    public static string ToJson(this ObsidianConfigModel obj)
    {
        return JsonSerializer.Serialize(obj);
    }
}