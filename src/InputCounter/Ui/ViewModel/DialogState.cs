using System.Threading.Tasks;

namespace InputCounter.Ui.ViewModel;

/// <summary>
/// Represents a dialog which is shown above the content of the window
/// </summary>
/// <param name="title">The title of the dialog</param>
/// <param name="message">The message of the dialog</param>
/// <param name="isBusy"><see langword="true"/> when the dialog shows a running process and can't be closed by the user</param>
internal sealed class DialogState(string title, string message, bool isBusy)
{
    /// <summary>
    /// The source for the <see cref="Closed"/> task
    /// </summary>
    private readonly TaskCompletionSource _closedSource = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>
    /// Gets the title
    /// </summary>
    public string Title { get; } = title;

    /// <summary>
    /// Gets the message
    /// </summary>
    public string Message { get; } = message;

    /// <summary>
    /// Gets the value which indicates whether the dialog shows a running process
    /// </summary>
    public bool IsBusy { get; } = isBusy;

    /// <summary>
    /// Gets the task which is completed when the dialog was closed
    /// </summary>
    public Task Closed => _closedSource.Task;

    /// <summary>
    /// Marks the dialog as closed
    /// </summary>
    public void SetClosed()
    {
        _closedSource.TrySetResult();
    }
}
