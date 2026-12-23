using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using InputCounter.Business;
using InputCounter.Common.Enums;
using InputCounter.Model.ViewProperty;
using InputCounter.Ui.View;

using System;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;

namespace InputCounter.Ui.ViewModel;

/// <summary>
/// Provides the logic for <see cref="MainWindow"/>
/// </summary>
internal sealed partial class MainWindowViewModel : ViewModelBase, IDisposable
{
    /// <summary>
    /// The instance for the interaction with the data
    /// </summary>
    private readonly DataManager _dataManager = new();

    // /// <summary>
    // /// Gets or sets the properties which are used by the <see cref="MainWindow"/>
    // /// </summary>
    [ObservableProperty]
    public partial MainWindowProperties ViewProperties { get; private set; } = new();
    
    #region Commands

    /// <summary>
    /// Opens the data window.
    /// </summary>
    [RelayCommand]
    private void ShowData()
    {
        RunOnUiThread(() =>
        {
            if (ViewProperties.AlwaysOnTop && Application.Current.MainWindow != null)
                Application.Current.MainWindow.Topmost = false;

            var dialog = new DataWindow { Owner = Application.Current.MainWindow };
            dialog.ShowDialog();

            if (ViewProperties.AlwaysOnTop && Application.Current.MainWindow != null)
                Application.Current.MainWindow.Topmost = true;
        });

    }
    #endregion

    /// <summary>
    /// Init the view model
    /// </summary>
    /// <returns>The awaitable task.</returns>
    public async Task InitViewModelAsync()
    {
        try
        {
            ViewProperties.WindowHeader = $"Input Counter - v{Assembly.GetExecutingAssembly().GetName().Version}";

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

        ViewProperties.StatsHeader = $"Statistics - Last update: {DateTime.Now:dd.MM.yyyy HH:mm:ss}";
        ViewProperties.StatsHeaderKeyboard = string.IsNullOrEmpty(ViewProperties.KeyboardStats.DateRange)
            ? "Keyboard"
            : $"Keyboard {ViewProperties.KeyboardStats.DateRange}";
        ViewProperties.StatsHeaderMouse = string.IsNullOrEmpty(ViewProperties.MouseStats.DateRange)
            ? "Mouse"
            : $"Mouse {ViewProperties.MouseStats.DateRange}";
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
        switch (type)
        {
            case StatisticType.Keyboard:
                // Display values
                ViewProperties.TotalCountKeyboard = _dataManager.ClickCountValues.TodayKeyboardComplete;
                ViewProperties.PreviousCountKeyboard = _dataManager.ClickCountValues.PreviousKeyboard.ToString("N0");

                // Progress bar
                var keyMaxReached = _dataManager.ClickCountValues.TodayKeyboard >
                                    _dataManager.ClickCountValues.PreviousKeyboard;
                ViewProperties.ProgressMaxKeyboard = keyMaxReached ? 1 : _dataManager.ClickCountValues.PreviousKeyboard;
                ViewProperties.ProgressCurrentKeyboard = keyMaxReached ? 0 : _dataManager.ClickCountValues.TodayKeyboard;
                ViewProperties.TotalCountPercentageKeyboard = _dataManager.ClickCountValues.PercentageKeyboard == 0
                    ? string.Empty
                    : $"{_dataManager.ClickCountValues.PercentageKeyboard:N2}%";
                break;
            case StatisticType.Mouse:
                // Display values
                ViewProperties.TotalCountMouse = _dataManager.ClickCountValues.TodayMouseComplete;
                ViewProperties.PreviousCountMouse = _dataManager.ClickCountValues.PreviousMouseComplete;

                // Progress bar
                var mouseMaxReached = _dataManager.ClickCountValues.TodayMouse >
                                      _dataManager.ClickCountValues.PreviousMouse;
                ViewProperties.ProgressMaxMouse = mouseMaxReached ? 1 : _dataManager.ClickCountValues.PreviousMouse;
                ViewProperties.ProgressCurrentMouse = mouseMaxReached ? 0 : _dataManager.ClickCountValues.TodayMouse;
                ViewProperties.TotalCountPercentageMouse = _dataManager.ClickCountValues.PercentageMouse == 0
                    ? string.Empty
                    : $"{_dataManager.ClickCountValues.PercentageMouse:N2}%";
                break;
        }
    }

    /// <summary>
    /// Init the database
    /// </summary>
    public async Task InitDataAsync()
    {
        var controller = await ShowProgress("Init", "Initializing database...");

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
            await controller.CloseAsync();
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

        _dataManager.KeyboardClicked -= OnDataManagerOnKeyboardClicked;
        _dataManager.MouseClicked -= OnDataManagerOnMouseClicked;
        _dataManager.StatsUpdated -= OnDataManagerOnStatsUpdated;
        
        _dataManager.Dispose();

        _disposed = true;
    }

}