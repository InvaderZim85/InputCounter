using InputCounter.Common.Enums;
using InputCounter.Properties;

using Serilog;

using System;
using System.Configuration;

namespace InputCounter.Common.Services;

/// <summary>
/// Provided access to persisted application settings.
/// </summary>
internal sealed class SettingsService : ISettingsService
{
    /// <inheritdoc />
    public bool AlwaysOnTop
    {
        get => Settings.Default.AlwaysOnTop;
        set => Settings.Default.AlwaysOnTop = value;
    }

    /// <inheritdoc />
    public TerminalTheme Theme
    {
        // Use the default theme when the saved value is unknown
        get => Enum.TryParse<TerminalTheme>(Settings.Default.Theme, out var theme) && Enum.IsDefined(theme)
            ? theme
            : TerminalTheme.Amber;
        set => Settings.Default.Theme = value.ToString();
    }

    /// <inheritdoc />
    public void Upgrade()
    {
        try
        {
            // The settings are stored per version, so a new version always starts with the default values (UpgradeRequired = true)
            if (!Settings.Default.UpgradeRequired)
                return;

            Settings.Default.Upgrade();
            Settings.Default.UpgradeRequired = false;
            Settings.Default.Save();
        }
        catch (ConfigurationErrorsException ex)
        {
            // The old settings are nice to have, so don't prevent the start of the application
            Log.Warning(ex, "The settings of the previous version could not be taken over.");
        }
    }

    /// <inheritdoc />
    public void Save()
    {
        Settings.Default.Save();
    }
}