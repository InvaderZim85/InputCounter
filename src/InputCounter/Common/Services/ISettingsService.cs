using InputCounter.Common.Enums;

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
    /// Gets or sets the color theme.
    /// </summary>
    TerminalTheme Theme { get; set; }

    /// <summary>
    /// Takes over the settings of the previous version, when the application was started for the first time after an update.
    /// </summary>
    void Upgrade();

    /// <summary>
    /// Saves the current settings.
    /// </summary>
    void Save();
}