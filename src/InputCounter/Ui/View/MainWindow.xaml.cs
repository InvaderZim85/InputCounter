using InputCounter.Common;

using System.ComponentModel;
using System.Windows;
using InputCounter.Ui.Controls;
using InputCounter.Ui.ViewModel;

using Serilog;

namespace InputCounter.Ui.View;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : TerminalWindow
{
    /// <summary>
    /// Indicates whether the asynchronous close operation is already running.
    /// </summary>
    private bool _isClosing;
    
    /// <summary>
    /// Creates a new instance of the <see cref="MainWindow"/>
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();

        Loaded += MainWindow_OnLoaded;
        Closing += MainWindow_OnClosing;
    }

    /// <summary>
    /// Occurs when the window was loaded
    /// </summary>
    /// <param name="sender">The <see cref="MainWindow"/></param>
    /// <param name="e">The event arguments</param>
    private async void MainWindow_OnLoaded(object sender, RoutedEventArgs e)
    {
        if (DataContext is not MainWindowViewModel viewModel) 
            return;

        viewModel.CloseRequested += (_, _) => Close();

        await viewModel.InitViewModelAsync();
        await viewModel.InitDataAsync();
    }

    /// <summary>
    /// Occurs when the window is closing
    /// </summary>
    /// <param name="sender">The <see cref="MainWindow"/></param>
    /// <param name="e">The event arguments</param>
    private async void MainWindow_OnClosing(object? sender, CancelEventArgs e)
    {
        if (_isClosing)
            return;

        e.Cancel = true;
        _isClosing = true;
        
        // Save the window position
        Log.Information("Save window position.");
        Helper.SaveWindowPosition(this);

        Log.Information("Close main window.");
        if (DataContext is MainWindowViewModel viewModel)
            await viewModel.CloseViewModelAsync();

        Close();
    }

    /// <summary>
    /// Occurs when the user hits the close button
    /// </summary>
    /// <param name="sender">The close button</param>
    /// <param name="e">The event arguments</param>
    private void ButtonClose_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}