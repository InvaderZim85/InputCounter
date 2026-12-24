using InputCounter.Common;
using InputCounter.Ui.Controls;
using InputCounter.Ui.ViewModel;

namespace InputCounter.Ui.View;

/// <summary>
/// 
/// </summary>
public partial class InfoWindow : TerminalWindow
{
    /// <summary>
    /// 
    /// </summary>
    public InfoWindow()
    {
        InitializeComponent();

        Loaded += (_, _) =>
        {
            if (DataContext is not InfoWindowViewModel viewModel)
                return;

            viewModel.CloseRequested += (_, _) => Close();
            viewModel.VersionNumber = Helper.GetVersion();
        };
    }
}