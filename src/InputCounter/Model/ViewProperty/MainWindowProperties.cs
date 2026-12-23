using CommunityToolkit.Mvvm.ComponentModel;

using InputCounter.Model.Stats;
using InputCounter.Properties;

using System.Windows;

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
    /// Gets or sets the stats header
    /// </summary>
    [ObservableProperty]
    public partial string StatsHeader { get; set; } = "Statistics";

    /// <summary>
    /// Gets or sets the header of the keyboard stats
    /// </summary>
    [ObservableProperty]
    public partial string StatsHeaderKeyboard { get; set; } = "Keyboard";

    /// <summary>
    /// Gets or sets the header of hte mouse stats
    /// </summary>
    [ObservableProperty] 
    public partial string StatsHeaderMouse { get; set; } = "Mouse";

    /// <summary>
    /// Gets or sets the value which indicates if the application should be always on top
    /// </summary>
    [ObservableProperty]
    public partial bool AlwaysOnTop { get; set; }

    /// <summary>
    /// Occurs when the value of <see cref="AlwaysOnTop"/> was changed.
    /// </summary>
    /// <param name="value">The new value.</param>
    partial void OnAlwaysOnTopChanged(bool value)
    {
        if (Application.Current.MainWindow == null)
            return;

        Application.Current.MainWindow.Topmost = value;
        Settings.Default.AlwaysOnTop = value;
        Settings.Default.Save();
    }
    #endregion

    /// <summary>
    /// Creates a new instance of the <see cref="MainWindowProperties"/>
    /// </summary>
    public MainWindowProperties()
    {
        AlwaysOnTop = Settings.Default.AlwaysOnTop;
    }
}