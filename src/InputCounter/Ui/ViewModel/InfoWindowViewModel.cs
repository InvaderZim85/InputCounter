using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

using InputCounter.Common;

using System;

namespace InputCounter.Ui.ViewModel;

internal sealed partial class InfoWindowViewModel : ObservableObject
{
    /// <summary>
    /// Occurs when closing the information window is requested.
    /// </summary>
    public event EventHandler? CloseRequested;

    /// <summary>
    /// Gets the application version number displayed in the information window.
    /// </summary>
    [ObservableProperty]
    public partial string VersionNumber { get; set; } = "v1.0.0.0";

    /// <summary>
    /// Gets the URL of the project's GitHub repository.
    /// </summary>
    public string GitHubUrl => "https://github.com/InvaderZim85/InputCounter";

    /// <summary>
    /// Gets the URL of the project license information.
    /// </summary>
    public string LicenceUrl => "https://github.com/InvaderZim85/InputCounter/blob/main/LICENSE";

    /// <summary>
    /// Gets the URL of the project license information.
    /// </summary>
    public string FontLicenceUrl => "https://github.com/InvaderZim85/InputCounter/tree/main/src/InputCounter/Assets/Fonts/IBMPlexMono-LICENSE.txt";
    
    /// <summary>
    /// Opens the project repository page on GitHub in the default browser.
    /// </summary>
    [RelayCommand]
    private void OpenLink(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return;
        
        Helper.OpenUrl(url);
    }

    /// <summary>
    /// Requests that the information window be closed.
    /// </summary>
    [RelayCommand]
    private void Close()
    {
        CloseRequested?.Invoke(this, EventArgs.Empty);
    }
}