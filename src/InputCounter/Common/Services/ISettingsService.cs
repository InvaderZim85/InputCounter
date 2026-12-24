namespace InputCounter.Common.Services;

/// <summary>
/// Provides access to persisted application settings.
/// </summary>
internal interface ISettingsService
{
    /// <summary>
    /// Gets or sets whether the main window should stay on top.
    /// </summary>
    bool AlwaysOnTop { get; set; }

    /// <summary>
    /// Saves the current settings.
    /// </summary>
    void Save();
}