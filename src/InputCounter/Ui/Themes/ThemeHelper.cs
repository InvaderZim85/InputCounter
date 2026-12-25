using InputCounter.Common.Enums;

using System;
using System.Collections.Generic;
using System.Linq;

namespace InputCounter.Ui.Themes;

/// <summary>
/// Provides helper methods for retrieving the terminal themes supported by the application.
/// </summary>
/// <remarks>
/// Theme lookups are keyed by theme name and use case-insensitive comparison. Available themes are initialized lazily from the <see cref="TerminalTheme"/> enumeration.
/// </remarks>
internal static class ThemeHelper
{
    /// <summary>
    /// Stores the terminal themes keyed by theme name for internal lookup.
    /// </summary>
    /// <remarks>
    /// Uses case-insensitive string comparison for theme names and is populated lazily when the available themes are requested.
    /// </remarks>
    private static readonly Dictionary<string, TerminalTheme> Themes = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Gets the names of all terminal themes supported by the application, except for the hidden ones (easter egg).
    /// </summary>
    /// <remarks>
    /// Initializes the theme lookup on first access if needed, then returns the theme names ordered ordinally and separated by commas.
    /// </remarks>
    public static string AvailableThemes
    {
        get
        {
            if (Themes.Count == 0)
                InitThemeDictionary();

            return string.Join(", ", Themes
                .Where(entry => entry.Value != TerminalTheme.Doom)
                .Select(entry => entry.Key)
                .OrderBy(theme => theme, StringComparer.Ordinal));
        }
    }

    /// <summary>
    /// Attempts to retrieve a terminal theme by name.
    /// </summary>
    /// <remarks>
    /// Initializes the internal theme lookup dictionary on first use if it has not already been populated.
    /// Theme name lookup is case-insensitive.
    /// </remarks>
    /// <param name="name"> The name of the terminal theme to retrieve.</param>
    /// <param name="theme"> When this method returns, contains the matching <see cref="TerminalTheme"/> value if the theme is found; otherwise, the default value.</param>
    /// <return>
    /// <c>true</c> if a theme with the specified name is found; otherwise, <c>false</c>.
    /// </return>
    public static bool TryGetTheme(string name, out TerminalTheme theme)
    {
        if (Themes.Count == 0)
            InitThemeDictionary();

        return Themes.TryGetValue(name, out theme);
    }

    /// <summary>
    /// Initializes the internal theme lookup dictionary with all available terminal theme values.
    /// </summary>
    /// <remarks>
    /// Theme names are added using their enum value names and mapped to the corresponding <see cref="TerminalTheme"/> values.
    /// </remarks>
    private static void InitThemeDictionary()
    {
        foreach (var theme in Enum.GetValues<TerminalTheme>())
            Themes.Add(theme.ToString(), theme);
    }
}