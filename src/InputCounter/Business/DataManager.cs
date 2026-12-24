using InputCounter.Common.Enums;
using InputCounter.Common.Hook;
using InputCounter.Data;
using InputCounter.Hooks;
using InputCounter.Model;
using InputCounter.Model.Stats;

using Serilog;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows;
using System.Windows.Input;

using Timer = System.Timers.Timer;

namespace InputCounter.Business;

/// <summary>
/// Provides the functions for the interaction with the data
/// </summary>
internal sealed class DataManager : IDisposable
{
    #region Events

    /// <summary>
    /// Occurs when the user hits a key on the keyboard
    /// </summary>
    public event EventHandler? KeyboardClicked;

    /// <summary>
    /// Occurs when the user hits a button on the mouse
    /// </summary>
    public event EventHandler? MouseClicked;

    /// <summary>
    /// Occurs when the statistics were updated
    /// </summary>
    public event EventHandler? StatsUpdated;

    #endregion

    #region Hooks

    /// <summary>
    /// The hook for the keyboard
    /// </summary>
    private GlobalKeyboardHook? _keyboardHook;

    /// <summary>
    /// The hook for the mouse
    /// </summary>
    private GlobalMouseHook? _mouseHook;

    #endregion
    
    /// <summary>
    /// Creates database contexts.
    /// </summary>
    private readonly IAppDbContextFactory _dbContextFactory;

    /// <summary>
    /// The stats timer
    /// </summary>
    private readonly Timer _statsTimer = new(TimeSpan.FromMinutes(1));

    /// <summary>
    /// The delay between queue checks.
    /// </summary>
    private static readonly TimeSpan QueuePollingInterval = TimeSpan.FromMilliseconds(50);

    /// <summary>
    /// The maximum number of queued entries processed in a single batch.
    /// </summary>
    private const int MaxQueueBatchSize = 100;
    
    /// <summary>
    /// Contains the keyboard key queue
    /// </summary>
    private readonly ConcurrentQueue<Key> _keyboardQueue = new();

    /// <summary>
    /// Contains the mouse action queue
    /// </summary>
    private readonly ConcurrentQueue<MouseActionType> _mouseQueue = new();

    /// <summary>
    /// Used to cancel the queue consumer.
    /// </summary>
    private CancellationTokenSource? _consumerCancellationTokenSource;

    /// <summary>
    /// The keyboard queue consumer task.
    /// </summary>
    private Task? _keyboardConsumerTask;

    /// <summary>
    /// The mouse queue consumer task.
    /// </summary>
    private Task? _mouseConsumerTask;

    /// <summary>
    /// Contains the value which indicates if the "stop" was requested
    /// </summary>
    private bool _stopRequested;

    /// <summary>
    /// Contains the value which indicates whether the manager was started.
    /// </summary>
    private bool _started;

    /// <summary>
    /// Contains the value which indicates whether the manager was disposed.
    /// </summary>
    private bool _disposed;

    /// <summary>
    /// The start date for the keyboard (needed for the day switch)
    /// </summary>
    private DateTime _startDateKeyboard;

    /// <summary>
    /// The start date for the mouse (needed for the day switch)
    /// </summary>
    private DateTime _startDateMouse;

    /// <summary>
    /// Contains the hash value of the statistics
    /// </summary>
    private int _statsHashValue;

    /// <summary>
    /// Gets the click count values
    /// </summary>
    public ClickCount ClickCountValues { get; } = new();

    /// <summary>
    /// Gets the statistics
    /// </summary>
    public Statistics Statistics { get; private set; } = new();

    /// <summary>
    /// Creates a new instance of the <see cref="DataManager"/>
    /// </summary>
    public DataManager(IAppDbContextFactory? dbContextFactor = null)
    {
        _dbContextFactory = dbContextFactor ?? new AppDbContextFactory();
        
        _statsTimer.Elapsed += StatsTimerOnElapsed;
        
        _startDateKeyboard = DateTime.Now;
        _startDateMouse = DateTime.Now;
    }

    /// <summary>
    /// Handles the statistics timer elapsed event and refreshes the current statistics.
    /// </summary>
    /// <param name="sender">The object that raised the elapsed event.</param>
    /// <param name="e">The elapsed event data.</param>
    private void StatsTimerOnElapsed(object? sender, ElapsedEventArgs e)
    {
        _ = RefreshStatisticsAsync();
    }

    /// <summary>
    /// Refreshes the current statistics.
    /// </summary>
    /// <returns>The awaitable task.</returns>
    private async Task RefreshStatisticsAsync()
    {
        try
        {
            // Disable the timer
            _statsTimer.Enabled = false;

            // Update the statistics
            await LoadStatisticsAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error while loading statistics.");
        }
        finally
        {
            if (!_stopRequested && !_disposed)
                _statsTimer.Enabled = true;
        }
    }

    #region General

    /// <summary>
    /// Prepares the databases
    /// </summary>
    /// <returns>The awaitable task</returns>
    public static async Task PrepareDatabaseAsync()
    {
        Log.Information("Prepare database.");
        
        await using var context = new AppDbContext();
        await context.PrepareKeyCountTableAsync();
        await context.PrepareMouseCountTableAsync();
    }

    #endregion

    #region Start / stop

    /// <summary>
    /// Starts the queue consumer and the hooks
    /// </summary>
    public void Start()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (_started)
            return;

        Log.Information("Start requested.");
        
        try
        {
            // Step 0: Preparation
            _stopRequested = false;
            _consumerCancellationTokenSource = new CancellationTokenSource();
            var cancellationToken = _consumerCancellationTokenSource.Token;
            
            // Step 1: Start the consumers
            Log.Information("> Attach consumer queues.");
            _keyboardConsumerTask = Task.Run(() => ConsumeKeyboardQueueAsync(cancellationToken), cancellationToken);
            _mouseConsumerTask = Task.Run(() => ConsumeMouseQueueAsync(cancellationToken), cancellationToken);
            

            // Step 2: Add the hooks
            Log.Information("> Attach hooks.");
            _keyboardHook = new GlobalKeyboardHook();
            _mouseHook = new GlobalMouseHook();

            // Step 2.1: Add the methods of the hooks
            Log.Information("> Attach hook events.");
            _keyboardHook.KeyPressed += OnKeyboardHookOnKeyPressed;
            _mouseHook.MouseEvent += OnMouseHookOnMouseEvent;

            // Step 3: Start the hooks
            Log.Information("> Start hooks.");
            _keyboardHook.Start();
            _mouseHook.Start();

            // Step 4: Start the stats timer
            _statsTimer.Start();

            _started = true;
        }
        catch (Exception ex)
        {
            Stop();

            Log.Error(ex, "An error has occurred.");
            MessageBox.Show(ex.Message, "Error");
        }
    }

    /// <summary>
    /// Handles mouse hook events by recording left and right button press actions and notifying subscribers when a mouse click is detected.
    /// </summary>
    /// <param name="_">The source of the event.</param>
    /// <param name="e">The mouse event data containing the detected mouse action.</param>
    private void OnMouseHookOnMouseEvent(object? _, CustomMouseEventArgs e)
    {
        if (e.Action is not (MouseActionType.LeftButtonDown or MouseActionType.RightButtonDown)) 
            return;

        AddMouseAction(e.Action);
        MouseClicked?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Handles a key press event from the global keyboard hook, records the pressed key, and raises the keyboard click notification.
    /// </summary>
    /// <param name="_">The event sender, which is not used.</param>
    /// <param name="e">The event data containing the pressed key.</param>
    private void OnKeyboardHookOnKeyPressed(object? _, KeyPressedArgs e)
    {
        AddKey(e.Key);
        KeyboardClicked?.Invoke(this, e);
    }

    /// <summary>
    /// Stops the queue consumer and the hooks.
    /// </summary>
    public void Stop()
    {
        StopAsync().ConfigureAwait(false).GetAwaiter().GetResult();
    }
    
    /// <summary>
    /// Stops the queue consumer and the hooks asynchronously.
    /// </summary>
    /// <returns>The awaitable task.</returns>
    public async Task StopAsync()
    {
        if (!_started)
            return;
        
        Log.Information("Stop requested.");
        
        // Step 1: Stop the statistics timer
        _statsTimer.Stop();

        // Step 2: Stop the hooks
        Log.Information("> Stop hooks.");
        if (_keyboardHook is not null)
        {
            _keyboardHook.KeyPressed -= OnKeyboardHookOnKeyPressed;
            _keyboardHook.Dispose();
            _keyboardHook = null;
        }

        if (_mouseHook is not null)
        {
            _mouseHook.MouseEvent -= OnMouseHookOnMouseEvent;
            _mouseHook.Dispose();
            _mouseHook = null;
        }

        // Step 3: Stop the consumer
        _stopRequested = true;

        if (_consumerCancellationTokenSource is not null)
            await _consumerCancellationTokenSource.CancelAsync().ConfigureAwait(false);

        // Step 4: Wait for the consumer tasks to stop
        Log.Information("> Wait for consumer tasks to stop.");
        await WaitForConsumerTasksAsync().ConfigureAwait(false);

        // Step 6: Flush remaining queued entries
        Log.Information("> Flush queues.");
        await FlushQueuesAsync(CancellationToken.None).ConfigureAwait(false);
        
        // Step 7: Clear the consumer references
        Log.Information("> Detach consumer queues.");
        _consumerCancellationTokenSource?.Dispose();
        _consumerCancellationTokenSource = null;
        _keyboardConsumerTask = null;
        _mouseConsumerTask = null;

        _started = false;
    }

    /// <summary>
    /// Waits until all consumer tasks have stopped.
    /// </summary>
    /// <returns>The awaitable task.</returns>
    private async Task WaitForConsumerTasksAsync()
    {
        var tasks = new[]
        {
            _keyboardConsumerTask,
            _mouseConsumerTask
        };

        var runningTasks = tasks
            .Where(task => task is not null)
            .Cast<Task>()
            .ToArray();

        try
        {
            await Task.WhenAll(runningTasks).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            // Expected when stopping the consumer
        }
    }
    
    /// <summary>
    /// Flushes all remaining queued entries to the database.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The awaitable task.</returns>
    private async Task FlushQueuesAsync(CancellationToken cancellationToken)
    {
        while (!_keyboardQueue.IsEmpty)
        {
            var keys = DequeueKeyboardBatch();

            if (keys.Count == 0)
                break;

            await using var context = _dbContextFactory.Create();
            await context.InsertKeysAsync(keys, cancellationToken).ConfigureAwait(false);
        }

        while (!_mouseQueue.IsEmpty)
        {
            var mouseActions = DequeueMouseBatch();

            if (mouseActions.Count == 0)
                break;

            await using var context = _dbContextFactory.Create();
            await context.InsertMouseActionsAsync(mouseActions, cancellationToken).ConfigureAwait(false);
        }
    }

    #endregion

    #region Add methods

    /// <summary>
    /// Adds the key to the queue
    /// </summary>
    /// <param name="key">The key which was pressed</param>
    private void AddKey(Key key)
    {
        if (_startDateKeyboard.Date != DateTime.Now.Date)
        {
            ClickCountValues.PreviousKeyboard = ClickCountValues.TodayKeyboard;
            ClickCountValues.TodayKeyboard = 1;

            _startDateKeyboard = DateTime.Now;
        }
        else
        {
            ClickCountValues.TodayKeyboard++;
        }

        _keyboardQueue.Enqueue(key);
    }

    /// <summary>
    /// Adds the mouse action to the queue (only left and right click would be added)
    /// </summary>
    /// <param name="action">The message which should be added</param>
    private void AddMouseAction(MouseActionType action)
    {
        if (_startDateMouse.Date != DateTime.Now.Date)
        {
            ClickCountValues.PreviousMouseLeft = ClickCountValues.TodayMouseLeft;
            ClickCountValues.PreviousMouseRight = ClickCountValues.TodayMouseRight;

            switch (action)
            {
                case MouseActionType.LeftButtonDown:
                    ClickCountValues.TodayMouseLeft = 1;
                    break;
                case MouseActionType.RightButtonDown:
                    ClickCountValues.TodayMouseRight = 1;
                    break;
            }

            _startDateMouse = DateTime.Now;
        }
        else
        {
            switch (action)
            {
                case MouseActionType.LeftButtonDown:
                    ClickCountValues.TodayMouseLeft++;
                    break;
                case MouseActionType.RightButtonDown:
                    ClickCountValues.TodayMouseRight++;
                    break;
            }
        }

        _mouseQueue.Enqueue(action);
    }

    #endregion

    #region Consumer

    /// <summary>
    /// Consumes the keyboard queue
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The awaitable task.</returns>
    private async Task ConsumeKeyboardQueueAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                if (_keyboardQueue.Count < MaxQueueBatchSize)
                {
                    await Task.Delay(QueuePollingInterval, cancellationToken).ConfigureAwait(false);
                    continue;
                }
                
                var keys = DequeueKeyboardBatch();

                if (keys.Count > 0)
                {
                    await using var context = _dbContextFactory.Create();
                    await context.InsertKeysAsync(keys, cancellationToken).ConfigureAwait(false);
                }

                await Task.Delay(QueuePollingInterval, cancellationToken).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
            // Expected when stopping the consumer.
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error while consuming the keyboard queue.");
        }
    }
    
    /// <summary>
    /// Dequeues a batch of keyboard entries.
    /// </summary>
    /// <returns>The dequeued keyboard entries.</returns>
    private List<Key> DequeueKeyboardBatch()
    {
        var result = new List<Key>(MaxQueueBatchSize);

        while (result.Count < MaxQueueBatchSize && _keyboardQueue.TryDequeue(out var key))
            result.Add(key);

        return result;
    }

    /// <summary>
    /// Consumes the mouse queue
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The awaitable task.</returns>
    private async Task ConsumeMouseQueueAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                if (_mouseQueue.Count < MaxQueueBatchSize)
                {
                    await Task.Delay(QueuePollingInterval, cancellationToken).ConfigureAwait(false);
                    continue;
                }

                var mouseActions = DequeueMouseBatch();

                if (mouseActions.Count > 0)
                {
                    await using var context = _dbContextFactory.Create();
                    await context.InsertMouseActionsAsync(mouseActions, cancellationToken).ConfigureAwait(false);
                }

                await Task.Delay(QueuePollingInterval, cancellationToken).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
            // Expected when stopping the consumer.
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error while consuming the mouse queue.");
        }
    }
    
    /// <summary>
    /// Dequeues a batch of mouse entries.
    /// </summary>
    /// <returns>The dequeued mouse entries.</returns>
    private List<MouseActionType> DequeueMouseBatch()
    {
        var result = new List<MouseActionType>(MaxQueueBatchSize);

        while (result.Count < MaxQueueBatchSize && _mouseQueue.TryDequeue(out var action))
            result.Add(action);

        return result;
    }


    #endregion

    #region Loading

    /// <summary>
    /// Loads the counts
    /// </summary>
    /// <returns>The awaitable task</returns>
    public async Task LoadCountsAsync()
    {
        await using var context = _dbContextFactory.Create();

        // Keyboard stats
        ClickCountValues.PreviousKeyboard = await context.LoadCountAsync(StatisticType.Keyboard, DateType.Yesterday);
        ClickCountValues.TodayKeyboard = await context.LoadCountAsync(StatisticType.Keyboard, DateType.Today);

        // Mouse stats
        var (previousLeft, previousRight) = await context.LoadMouseCountAsync(DateType.Yesterday);
        var (todayLeft, todayRight) = await context.LoadMouseCountAsync(DateType.Today);
        ClickCountValues.PreviousMouseLeft = previousLeft;
        ClickCountValues.PreviousMouseRight = previousRight;
        ClickCountValues.TodayMouseLeft = todayLeft;
        ClickCountValues.TodayMouseRight = todayRight;
    }

    /// <summary>
    /// Loads the statistics
    /// </summary>
    /// <returns>The awaitable task</returns>
    public async Task LoadStatisticsAsync()
    {
        await using var context = _dbContextFactory.Create();
        Statistics = await context.LoadStatisticsAsync();

        var statsHash = Statistics.GetHashCode();

        if (_statsHashValue == statsHash)
            return;

        _statsHashValue = statsHash;

        StatsUpdated?.Invoke(this, EventArgs.Empty);
    }

    #endregion

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed)
            return;
        
        Stop();

        _statsTimer.Elapsed -= StatsTimerOnElapsed;
        _statsTimer.Dispose();

        KeyboardClicked = null;
        MouseClicked = null;
        StatsUpdated = null;

        _disposed = true;
    }
}