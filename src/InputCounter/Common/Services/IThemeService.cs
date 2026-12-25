using InputCounter.Common.Enums;

namespace InputCounter.Common.Services;

/// <summary>
/// Provides methods for changing the color theme of the application.
/// </summary>
internal interface IThemeService
{
    /// <summary>
    /// Applies the theme to all windows.
    /// </summary>
    /// <param name="theme">The theme.</param>
    void Apply(TerminalTheme theme);
}
