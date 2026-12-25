using CommunityToolkit.Mvvm.Input;

using InputCounter.Business;
using InputCounter.Common;
using InputCounter.Common.Enums;
using InputCounter.Common.Services;
using InputCounter.Model.ViewProperty;
using InputCounter.Ui.Themes;

using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace InputCounter.Ui.ViewModel;

/// <summary>
/// Provides the logic for the main window.
/// </summary>
internal sealed partial class MainWindowViewModel : ViewModelBase, IDisposable
{
    /// <summary>
    /// Occurs when the user wants to close the window via the command line.
    /// </summary>
    public event EventHandler? CloseRequested;
    
    /// <summary>
    /// The instance for the interaction with the data
    /// </summary>
    private readonly DataManager _dataManager;

    /// <summary>
    /// Provides access to persist application settings.
    /// </summary>
    private readonly ISettingsService _settingsService;

    /// <summary>
    /// Provides methods for opening dialogs.
    /// </summary>
    private readonly IDialogService _dialogService;

    /// <summary>
    /// Provides methods for changing the color theme.
    /// </summary>
    private readonly IThemeService _themeService;

    /// <summary>
    /// The timer that updates the clock-related view state at regular intervals.
    /// </summary>
    private readonly DispatcherTimer _clockTimer = new()
    {
        Interval = TimeSpan.FromSeconds(1)
    };

    /// <summary>
    /// The timer that controls the display duration of informational messages.
    /// </summary>
    private readonly DispatcherTimer _infoTimer = new()
    {
        Interval = TimeSpan.FromSeconds(5)
    };

    // /// <summary>
    // /// Gets or sets the properties which are used by the <see cref="MainWindow"/>
    // /// </summary>
    public MainWindowProperties ViewProperties { get; } = new();
    
    /// <summary>
    /// Creates a new instance of the <see cref="MainWindowViewModel"/>.
    /// </summary>
    public MainWindowViewModel() : this(new DataManager(), new SettingsService(), new DialogService(), new ThemeService()) { }

    /// <summary>
    /// Creates a new instance of the <see cref="MainWindowViewModel"/>.
    /// </summary>
    /// <param name="dataManager">The data manager.</param>
    /// <param name="settingsService">The settings service.</param>
    /// <param name="dialogService">The dialog service.</param>
    /// <param name="themeService">The theme service.</param>
    internal MainWindowViewModel(
        DataManager dataManager,
        ISettingsService settingsService,
        IDialogService dialogService,
        IThemeService themeService)
    {
        _dataManager = dataManager;
        _settingsService = settingsService;
        _dialogService = dialogService;
        _themeService = themeService;
    }
    
    /// <summary>
    /// Init the view model
    /// </summary>
    /// <returns>The awaitable task.</returns>
    public async Task InitViewModelAsync()
    {
        try
        {
            ViewProperties.PropertyChanged += ViewPropertiesOnPropertyChanged;
            ViewProperties.AlwaysOnTop = _settingsService.AlwaysOnTop;
            ViewProperties.Version = Helper.GetVersion();
            ViewProperties.WindowHeader = $"Input Counter - {ViewProperties.Version}";

            // Add the clock event
            _clockTimer.Tick += OnClockTimerOnTick;
            _clockTimer.Start();
            
            // Add the info timer event
            _infoTimer.Tick += OnInfoTimerOnTick;
            
            // Add the events
            _dataManager.KeyboardClicked += OnDataManagerOnKeyboardClicked;
            _dataManager.MouseClicked += OnDataManagerOnMouseClicked;
            _dataManager.StatsUpdated += OnDataManagerOnStatsUpdated;

            _dataManager.Start();
        }
        catch (Exception ex)
        {
            await ShowErrorAsync(ex);
        }
    }

    /// <summary>
    /// Updates the displayed clock text when the clock timer raises a tick event.
    /// </summary>
    /// <param name="_">The source of the timer tick event.</param>
    /// <param name="eventArgs">The event data associated with the timer tick.</param>
    private void OnClockTimerOnTick(object? _, EventArgs eventArgs)
    {
        ViewProperties.ClockText = DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Displays an informational message and restarts the timer that controls how long it remains visible.
    /// </summary>
    /// <param name="message">The informational message to display.</param>
    private void ShowInfoMessage(string message)
    {
        ViewProperties.InfoMessage = message;
        
        // Stop the timer if it's running and restart it
        _infoTimer.Stop();
        _infoTimer.Start();
    }
    
    /// <summary>
    /// Handles the information timer tick by clearing the displayed information message and stopping the timer.
    /// </summary>
    /// <param name="_">The source of the timer tick event.</param>
    /// <param name="eventArgs">The event data for the timer tick.</param>
    private void OnInfoTimerOnTick(object? _, EventArgs eventArgs)
    {
        ViewProperties.InfoMessage = string.Empty;
        
        _infoTimer.Stop();
    }

    /// <summary>
    /// Displays a shutdown message and raises the close request event.
    /// </summary>
    private void RaiseCloseEvent()
    {
        ShowInfoMessage("Shutdown initiated...");
        
        CloseRequested?.Invoke(this, EventArgs.Empty);
    }
    
    #region Commands

    /// <summary>
    /// Executes the input of the command line.
    /// </summary>
    [RelayCommand]
    private void ExecuteInput()
    {
        var input = ViewProperties.CommandText.Trim();
        ViewProperties.CommandText = string.Empty;

        switch (input.ToLowerInvariant())
        {
            case "":
                break;
            case "help":
                SetStatus("Commands: top, data, color, info, close, help");
                break;
            case "top":
                ViewProperties.AlwaysOnTop = !ViewProperties.AlwaysOnTop;
                SetStatus($"Always on top: {(ViewProperties.AlwaysOnTop ? "on" : "off")}");
                break;
            case "data":
                ShowData();
                break;
            case "close":
                RaiseCloseEvent();
                break;
            case "info":
                ShowInfo();
                break;
            case var command when command == "color" || command.StartsWith("color ", StringComparison.Ordinal):
                ChangeColor(command["color".Length..].Trim());
                break;
            case "42":
                ShowInfoMessage("Don't panic!");
                break;
            case "69":
                ShowInfoMessage("Nice!");
                break;
            case "420":
                ShowInfoMessage("Peace bro!");
                break;
            default:
                SetStatus($"Unknown command \"{input}\". Type help for commands.", true);
                break;
        }
    }

    /// <summary>
    /// Changes the color theme and saves it. Shows the available colors when no color was specified.
    /// </summary>
    /// <param name="name">The name of the color.</param>
    private void ChangeColor(string name)
    {
        var available = ThemeHelper.AvailableThemes;

        if (string.IsNullOrEmpty(name))
        {
            SetStatus($"Color: {_settingsService.Theme}. Available: {available}. Example: color green");
            return;
        }

        if (!ThemeHelper.TryGetTheme(name, out var theme))
        {
            SetStatus($"Unknown color \"{name}\". Available: {available}", true);
            ShowInfoMessage($"Unknown color \"{name}\"");
            return;
        }
        
        _themeService.Apply(theme);
        _settingsService.Theme = theme;
        _settingsService.Save();

        SetStatus($"Color: {theme}");
            
        ShowInfoMessage(theme == TerminalTheme.Doom
            ? "You were not supposed to find this."
            : $"Theme changed to \"{name}\"");
    }

    /// <summary>
    /// Opens the data window.
    /// </summary>
    [RelayCommand]
    private void ShowData()
    {
        RunOnUiThread(() =>
        {
            var restoreAlwaysOnTop = ViewProperties.AlwaysOnTop;

            if (restoreAlwaysOnTop)
                ViewProperties.AlwaysOnTop = false;

            try
            {
                ShowInfoMessage("Data window opened.");
                
                _dialogService.ShowDataWindow();
            }
            finally
            {
                if (restoreAlwaysOnTop)
                    ViewProperties.AlwaysOnTop = true;
            }
        });
    }

    /// <summary>
    /// Displays the information window on the UI thread, temporarily disabling the always-on-top setting while it is shown.
    /// </summary>
    private void ShowInfo()
    {
        RunOnUiThread(() =>
        {
            var restoreAlwaysOnTop = ViewProperties.AlwaysOnTop;

            if (restoreAlwaysOnTop)
                ViewProperties.AlwaysOnTop = false;

            try
            {
                ShowInfoMessage("Info window opened.");
                
                _dialogService.ShowInfoWindow();
            }
            finally
            {
                if (restoreAlwaysOnTop)
                    ViewProperties.AlwaysOnTop = true;
            }
        });        
    }

    /// <summary>
    /// Requests the main window to close.
    /// </summary>
    [RelayCommand]
    private void Close()
    {
        RaiseCloseEvent();
    }

    #endregion

    /// <summary>
    /// Handles changes of the view properties.
    /// </summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The event arguments.</param>
    private void ViewPropertiesOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(MainWindowProperties.AlwaysOnTop))
            return;

        _settingsService.AlwaysOnTop = ViewProperties.AlwaysOnTop;
        _settingsService.Save();
    }


    /// <summary>
    /// Handles updated statistics notifications and refreshes the displayed statistics on the UI thread.
    /// </summary>
    /// <param name="o">The source of the event.</param>
    /// <param name="eventArgs">The event data.</param>
    private void OnDataManagerOnStatsUpdated(object? o, EventArgs eventArgs)
    {
        RunOnUiThread(UpdateStatisticsValues);
    }

    /// <summary>
    /// Refreshes the displayed keyboard and mouse statistics and updates the statistics header text.
    /// </summary>
    private void UpdateStatisticsValues()
    {
        ViewProperties.KeyboardStats = _dataManager.Statistics.KeyboardStats;
        ViewProperties.MouseStats = _dataManager.Statistics.MouseStats;

        SetStatus($"Last update: {DateTime.Now:dd.MM.yyyy HH:mm:ss}. Type help for commands.");
    }

    /// <summary>
    /// Handles a mouse click event from the data manager and updates the mouse statistics on the UI thread.
    /// </summary>
    /// <param name="o">The source of the event.</param>
    /// <param name="eventArgs">The event data.</param>
    private void OnDataManagerOnMouseClicked(object? o, EventArgs eventArgs)
    {
        RunOnUiThread(() => SetValues(StatisticType.Mouse));
    }

    /// <summary>
    /// Handles keyboard click notifications from the data manager and updates the keyboard statistics.
    /// </summary>
    /// <param name="o">The source of the event.</param>
    /// <param name="eventArgs">The event data.</param>
    private void OnDataManagerOnKeyboardClicked(object? o, EventArgs eventArgs)
    {
        RunOnUiThread(() => SetValues(StatisticType.Keyboard));
    }

    /// <summary>
    /// Sets the values
    /// </summary>
    /// <param name="type">The stats type</param>
    private void SetValues(StatisticType type)
    {
        var values = _dataManager.ClickCountValues;

        switch (type)
        {
            case StatisticType.Keyboard:
                // Display values
                ViewProperties.TotalCountKeyboard = values.TodayKeyboard.ToString("N0");
                ViewProperties.PreviousCountKeyboard = values.PreviousKeyboard.ToString("N0");
                ViewProperties.TotalCountPercentageKeyboard = values.PercentageKeyboardText;

                // Progress bar
                (ViewProperties.ProgressMaxKeyboard, ViewProperties.ProgressCurrentKeyboard) =
                    GetProgress(values.TodayKeyboard, values.PreviousKeyboard);
                break;
            case StatisticType.Mouse:
                // Display values
                ViewProperties.TotalCountMouse = values.TodayMouse.ToString("N0");
                ViewProperties.TodayMouseButtons = values.TodayMouseButtons;
                ViewProperties.PreviousCountMouse = values.PreviousMouseComplete;
                ViewProperties.TotalCountPercentageMouse = values.PercentageMouseText;

                // Progress bar
                (ViewProperties.ProgressMaxMouse, ViewProperties.ProgressCurrentMouse) =
                    GetProgress(values.TodayMouse, values.PreviousMouse);
                break;
        }
    }

    /// <summary>
    /// Gets the values for the progress bar
    /// </summary>
    /// <param name="today">The value of today</param>
    /// <param name="previous">The previous value</param>
    /// <returns>The max. value and the current value. The bar is empty when there is no previous value and full when it was exceeded</returns>
    private static (int Max, int Current) GetProgress(int today, int previous)
    {
        return previous == 0 ? (1, 0) : (previous, Math.Min(today, previous));
    }

    /// <summary>
    /// Sets the status text
    /// </summary>
    /// <param name="text">The text</param>
    /// <param name="isWarning"><see langword="true"/> to show the warning symbol, otherwise <see langword="false"/> (optional)</param>
    private void SetStatus(string text, bool isWarning = false)
    {
        ViewProperties.StatusText = text;
        ViewProperties.IsStatusWarning = isWarning;
    }

    /// <summary>
    /// Init the database
    /// </summary>
    public async Task InitDataAsync()
    {
        var progress = await ShowProgressAsync("Init", "Initializing database...");

        try
        {
            await DataManager.PrepareDatabaseAsync();
            
            // Load / set the counts
            await _dataManager.LoadCountsAsync();
            
            RunOnUiThread(() =>
            {
                SetValues(StatisticType.Keyboard);
                SetValues(StatisticType.Mouse);    
            });

            // Load the statistics
            await _dataManager.LoadStatisticsAsync();
            RunOnUiThread(UpdateStatisticsValues);
        }
        catch (Exception ex)
        {
            await ShowErrorAsync(ex);
        }
        finally
        {
            progress.Dispose();
        }
    }

    /// <summary>
    /// Occurs when the view model will be closed.
    /// </summary>
    /// <returns>The awaitable task.</returns>
    public async Task CloseViewModelAsync()
    {
        await DisposeAsync();
    }

    /// <summary>
    /// Indicates whether the view model has already been disposed.
    /// </summary>
    private bool _disposed;

    /// <summary>
    /// Disposes the view model asynchronously.
    /// </summary>
    /// <returns>The awaitable task.</returns>
    private async Task DisposeAsync()
    {
        if (_disposed)
            return;

        _clockTimer.Stop();
        _clockTimer.Tick -= OnClockTimerOnTick;
        
        _infoTimer.Stop();
        _infoTimer.Tick -= OnInfoTimerOnTick;
        
        ViewProperties.PropertyChanged -= ViewPropertiesOnPropertyChanged;

        _dataManager.KeyboardClicked -= OnDataManagerOnKeyboardClicked;
        _dataManager.MouseClicked -= OnDataManagerOnMouseClicked;
        _dataManager.StatsUpdated -= OnDataManagerOnStatsUpdated;

        await _dataManager.StopAsync();

        _dataManager.Dispose();

        _disposed = true;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed)
            return;

        _clockTimer.Stop();
        _clockTimer.Tick -= OnClockTimerOnTick;
        
        _infoTimer.Stop();
        _infoTimer.Tick -= OnInfoTimerOnTick;
        
        ViewProperties.PropertyChanged -= ViewPropertiesOnPropertyChanged;
        
        _dataManager.KeyboardClicked -= OnDataManagerOnKeyboardClicked;
        _dataManager.MouseClicked -= OnDataManagerOnMouseClicked;
        _dataManager.StatsUpdated -= OnDataManagerOnStatsUpdated;
        
        _dataManager.Dispose();

        _disposed = true;
    }

}