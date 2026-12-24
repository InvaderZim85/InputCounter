using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using InputCounter.Business;
using InputCounter.Common;
using InputCounter.Common.Enums;
using InputCounter.Common.Services;
using InputCounter.Model.ViewProperty;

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
    /// The timer that updates the clock-related view state at regular intervals.
    /// </summary>
    private readonly DispatcherTimer _clockTimer = new()
    {
        Interval = TimeSpan.FromSeconds(1)
    };

    // /// <summary>
    // /// Gets or sets the properties which are used by the <see cref="MainWindow"/>
    // /// </summary>
    [ObservableProperty]
    public partial MainWindowProperties ViewProperties { get; private set; } = new();
    
    /// <summary>
    /// Occurs when the user wants to close the window via the command line.
    /// </summary>
    public event EventHandler? CloseRequested;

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
                SetStatus("Commands: top, data, close, info, help");
                break;
            case "top":
                ViewProperties.AlwaysOnTop = !ViewProperties.AlwaysOnTop;
                SetStatus($"Always on top: {(ViewProperties.AlwaysOnTop ? "on" : "off")}");
                break;
            case "data":
                ShowData();
                break;
            case "close":
                CloseRequested?.Invoke(this, EventArgs.Empty);
                break;
            case "info":
                ShowInfo();
                break;
            default:
                SetStatus($"Unknown command \"{input}\". Type help for commands.", true);
                break;
        }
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
                _dialogService.ShowInfoWindow();
            }
            finally
            {
                if (restoreAlwaysOnTop)
                    ViewProperties.AlwaysOnTop = true;
            }
        });        
    }

    #endregion

    /// <summary>
    /// Creates a new instance of the <see cref="MainWindowViewModel"/>.
    /// </summary>
    public MainWindowViewModel() : this(new DataManager(), new SettingsService(), new DialogService()) { }

    /// <summary>
    /// Creates a new instance of the <see cref="MainWindowViewModel"/>.
    /// </summary>
    /// <param name="dataManager">The data manager.</param>
    /// <param name="settingsService">The settings service.</param>
    /// <param name="dialogService">The dialog service.</param>
    internal MainWindowViewModel(
        DataManager dataManager,
        ISettingsService settingsService,
        IDialogService dialogService)
    {
        _dataManager = dataManager;
        _settingsService = settingsService;
        _dialogService = dialogService;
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
    /// <param name="o">The source of the timer tick event.</param>
    /// <param name="eventArgs">The event data associated with the timer tick.</param>
    private void OnClockTimerOnTick(object? o, EventArgs eventArgs)
    {
        ViewProperties.ClockText = DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
    }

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
    /// Occurs when the view model will be closed
    /// </summary>
    public void CloseViewModel()
    {
        Dispose();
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
        
        ViewProperties.PropertyChanged -= ViewPropertiesOnPropertyChanged;
        
        _dataManager.KeyboardClicked -= OnDataManagerOnKeyboardClicked;
        _dataManager.MouseClicked -= OnDataManagerOnMouseClicked;
        _dataManager.StatsUpdated -= OnDataManagerOnStatsUpdated;
        
        _dataManager.Dispose();

        _disposed = true;
    }

}