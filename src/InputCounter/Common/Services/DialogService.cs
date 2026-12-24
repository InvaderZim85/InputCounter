using System.Windows;
using InputCounter.Ui.View;

namespace InputCounter.Common.Services;

/// <summary>
/// Provides methods for opening application dialogs.
/// </summary>
internal sealed class DialogService : IDialogService
{
    /// <inheritdoc />
    public void ShowDataWindow()
    {
        var dialog = new DataWindow
        {
            Owner = Application.Current.MainWindow
        };

        dialog.ShowDialog();
    }

    /// <inheritdoc />
    public void ShowInfoWindow()
    {
        var dialog = new InfoWindow
        {
            Owner = Application.Current.MainWindow
        };

        dialog.ShowDialog();
    }
}