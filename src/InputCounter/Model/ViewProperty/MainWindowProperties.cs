using CommunityToolkit.Mvvm.ComponentModel;

using InputCounter.Model.Stats;

using System;
using System.Globalization;

namespace InputCounter.Model.ViewProperty;

/// <summary>
/// Provides the properties for the main window
/// </summary>
internal sealed partial class MainWindowProperties : ObservableObject
{
    #region Keyboard

    /// <summary>
    /// Gets or sets the total count of the keyboard
    /// </summary>
    [ObservableProperty]
    public partial string TotalCountKeyboard { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the percentage of the total count
    /// </summary>
    [ObservableProperty]
    public partial string TotalCountPercentageKeyboard { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the previous count of the keyboard
    /// </summary>
    [ObservableProperty]
    public partial string PreviousCountKeyboard { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the max progress value
    /// </summary>
    [ObservableProperty]
    public partial int ProgressMaxKeyboard { get; set; } = 100;

    /// <summary>
    /// Gets or sets the current progress of the keyboard
    /// </summary>
    [ObservableProperty]
    public partial int ProgressCurrentKeyboard { get; set; }

    /// <summary>
    /// Gets or sets the keyboard stats
    /// </summary>
    [ObservableProperty]
    public partial KeyboardStats KeyboardStats { get; set; } = new();
    
    #endregion

    #region Mouse

    /// <summary>
    /// Gets or sets the total count of the keyboard
    /// </summary>
    [ObservableProperty]
    public partial string TotalCountMouse { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the left and right click count of the mouse
    /// </summary>
    [ObservableProperty]
    public partial string TodayMouseButtons { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the total count in percentage for the mouse
    /// </summary>
    [ObservableProperty]
    public partial string TotalCountPercentageMouse { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the previous count of the keyboard
    /// </summary>
    [ObservableProperty]
    public partial string PreviousCountMouse { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the max progress of the mouse
    /// </summary>
    [ObservableProperty]
    public partial int ProgressMaxMouse { get; set; } = 100;

    /// <summary>
    /// Gets or sets the current progress of the mouse
    /// </summary>
    [ObservableProperty]
    public partial int ProgressCurrentMouse { get; set; }

    /// <summary>
    /// Gets or sets the mouse statistics
    /// </summary>
    [ObservableProperty]
    public partial MouseStats MouseStats { get; set; } = new();

    #endregion

    #region General

    /// <summary>
    /// Gets or sets the window header
    /// </summary>
    [ObservableProperty]
    public partial string WindowHeader { get; set; } = "Input Counter";

    /// <summary>
    /// Gets or sets the version of the application
    /// </summary>
    [ObservableProperty]
    public partial string Version { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the status text (last update or the answer of the command line)
    /// </summary>
    [ObservableProperty]
    public partial string StatusText { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the value which indicates whether the status text is a warning
    /// </summary>
    [ObservableProperty]
    public partial bool IsStatusWarning { get; set; }

    /// <summary>
    /// Gets or sets the input of the command line
    /// </summary>
    [ObservableProperty]
    public partial string CommandText { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the value which indicates if the application should be always on top
    /// </summary>
    [ObservableProperty]
    public partial bool AlwaysOnTop { get; set; }

    /// <summary>
    /// Gets or sets the current clock text.
    /// </summary>
    [ObservableProperty]
    public partial string ClockText { get; set; } = DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture);

    /// <summary>
    /// Gets or sets the informational message displayed in the main window.
    /// </summary>
    [ObservableProperty]
    public partial string InfoMessage { get; set; } = string.Empty;

    #endregion
}