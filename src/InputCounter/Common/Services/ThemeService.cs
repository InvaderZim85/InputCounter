using InputCounter.Common.Enums;
using InputCounter.Ui.Themes;

using System.Linq;
using System.Windows;

namespace InputCounter.Common.Services;

/// <summary>
/// Provides methods for changing the color theme of the application.
/// </summary>
internal sealed class ThemeService : IThemeService
{
    /// <inheritdoc />
    public void Apply(TerminalTheme theme)
    {
        var palette = Application.Current.Resources.MergedDictionaries.OfType<PaletteDictionary>().First();
        palette.Theme = theme;
    }
}
