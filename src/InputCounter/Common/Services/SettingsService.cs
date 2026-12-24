using InputCounter.Properties;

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
    public void Save()
    {
        Settings.Default.Save();
    }
}