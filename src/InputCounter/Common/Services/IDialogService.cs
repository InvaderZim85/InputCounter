namespace InputCounter.Common.Services;

/// <summary>
/// Provides methods for opening application dialogs.
/// </summary>
internal interface IDialogService
{
    /// <summary>
    /// Shows the data window as a modal dialog.
    /// </summary>
    void ShowDataWindow();

    /// <summary>
    /// Shows the information window as a modal dialog.
    /// </summary>
    void ShowInfoWindow();
}