using CommunityToolkit.Mvvm.ComponentModel;

using MahApps.Metro.Controls.Dialogs;

using Serilog;

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

namespace InputCounter.Ui.ViewModel;

/// <summary>
/// Provides the base functions of a view model
/// </summary>
internal abstract class ViewModelBase : ObservableObject
{
    /// <summary>
    /// The instance of the mah apps dialog coordinator
    /// </summary>
    private readonly IDialogCoordinator _dialogCoordinator;

    /// <summary>
    /// Creates a new instance of the <see cref="ViewModelBase"/>
    /// </summary>
    protected ViewModelBase()
    {
        _dialogCoordinator = DialogCoordinator.Instance;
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
        await _dialogCoordinator.ShowMessageAsync(this, "Error", $"An error has occurred: {ex.Message}");
    }

    /// <summary>
    /// Shows a progress dialog
    /// </summary>
    /// <param name="title">The title of the dialog</param>
    /// <param name="message">The message of the dialog</param>
    /// <param name="setIndeterminate">true to set the controller to indeterminate, otherwise false (optional)</param>
    /// <returns>The progress controller</returns>
    protected async Task<ProgressDialogController> ShowProgress(string title, string message, bool setIndeterminate = true)
    {
        var controller = await _dialogCoordinator.ShowProgressAsync(this, title, message);
        if (setIndeterminate)
            controller.SetIndeterminate();

        return controller;
    }
    
    
}