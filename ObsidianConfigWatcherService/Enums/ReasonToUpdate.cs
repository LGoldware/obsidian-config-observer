namespace ObsidianConfigWatcherService.Enums;

/// <summary>
/// Enum of reasons to execute update
/// </summary>
public enum ReasonToUpdate
{
    /// <summary>
    /// Count vaults has been changed
    /// </summary>
    ChangedCountOfVaults,
    
    /// <summary>
    /// Property "Open" is exist in some vault
    /// </summary>
    OpenPropertyExist,
    
    /// <summary>
    /// No reasons to update
    /// </summary>
    NoReason,
}