using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using Serilog;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace InputCounter.Ui.ViewModel;

/// <summary>
/// Provides the base functions of a view model
/// </summary>
internal abstract partial class ViewModelBase : ObservableObject
{
    /// <summary>
    /// Contains the open dialogs. The last one is visible.
    /// </summary>
    private readonly List<DialogState> _openDialogs = [];

    /// <summary>
    /// Gets the visible dialog or <see langword="null"/> when no dialog is open. The dialog is rendered by the template of the window.
    /// </summary>
    [ObservableProperty]
    public partial DialogState? Dialog { get; private set; }

    /// <summary>
    /// Closes the visible dialog (only possible if the dialog doesn't show a running process).
    /// </summary>
    [RelayCommand]
    private void CloseDialog()
    {
        if (Dialog is { IsBusy: false } dialog)
            RemoveDialog(dialog);
    }

    /// <summary>
    /// Adds a new dialog and shows it.
    /// </summary>
    /// <param name="dialog">The dialog</param>
    private void AddDialog(DialogState dialog)
    {
        RunOnUiThread(() =>
        {
            _openDialogs.Add(dialog);
            Dialog = dialog;
        });
    }

    /// <summary>
    /// Removes the dialog and shows the previous one (if there is any).
    /// </summary>
    /// <param name="dialog">The dialog</param>
    private void RemoveDialog(DialogState dialog)
    {
        RunOnUiThread(() =>
        {
            _openDialogs.Remove(dialog);
            Dialog = _openDialogs.LastOrDefault();
            dialog.SetClosed();
        });
    }

    /// <summary>
    /// Runs the specified action on the UI thread.
    /// </summary>
    /// <param name="action">The action to run.</param>
    protected void RunOnUiThread(Action action)
    {
        var dispatcher = Application.Current?.Dispatcher;

        if (dispatcher is null || dispatcher.CheckAccess())
        {
            action();
            return;
        }

        dispatcher.Invoke(action);
    }

    /// <summary>
    /// Runs the specified asynchronous action on the UI thread.
    /// </summary>
    /// <param name="action">The action to run.</param>
    /// <returns>The awaitable task.</returns>
    protected Task RunOnUiThreadAsync(Func<Task> action)
    {
        var dispatcher = Application.Current?.Dispatcher;

        if (dispatcher is null || dispatcher.CheckAccess())
            return action();

        return dispatcher.InvokeAsync(action, DispatcherPriority.Normal).Task.Unwrap();
    }
    
    /// <summary>
    /// Shows an error message
    /// </summary>
    /// <param name="ex">The exception which was thrown</param>
    /// <param name="caller">The name of the method, which calls this method. Value will be filled automatically</param>
    /// <returns>The awaitable task</returns>
    protected async Task ShowErrorAsync(Exception ex, [CallerMemberName] string caller = "")
    {
        Log.Error(ex, "An error has occurred. Caller: {caller}", caller);

        var dialog = new DialogState("Error", $"An error has occurred: {ex.Message}", false);
        AddDialog(dialog);

        await dialog.Closed;
    }

    /// <summary>
    /// Shows a progress dialog
    /// </summary>
    /// <param name="title">The title of the dialog</param>
    /// <param name="message">The message of the dialog</param>
    /// <returns>The progress dialog. Dispose it to close the dialog</returns>
    protected async Task<IDisposable> ShowProgressAsync(string title, string message)
    {
        var dialog = new DialogState(title, message, true);
        AddDialog(dialog);

        // Give the UI the chance to render the dialog before the work starts
        await Dispatcher.Yield(DispatcherPriority.ContextIdle);

        return new ProgressScope(() => RemoveDialog(dialog));
    }

    /// <summary>
    /// Closes a progress dialog when it's disposed
    /// </summary>
    /// <param name="close">The action which closes the dialog</param>
    private sealed class ProgressScope(Action close) : IDisposable
    {
        /// <inheritdoc />
        public void Dispose()
        {
            close();
        }
    }
}