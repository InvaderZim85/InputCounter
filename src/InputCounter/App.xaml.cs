using InputCounter.Common;
using InputCounter.Common.Services;
using InputCounter.Data;
using InputCounter.Ui.View;

using Serilog;

using System;
using System.Windows;

namespace InputCounter;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    /// <summary>
    /// The main window
    /// </summary>
    private MainWindow? _mainWindow;

    /// <summary>
    /// Occurs when the window will be started
    /// </summary>
    /// <param name="sender">The <see cref="App"/></param>
    /// <param name="e">The event arguments</param>
    private async void App_OnStartup(object sender, StartupEventArgs e)
    {
        Helper.InitLogger();

        try
        {
            Log.Information("Start InputCounter.");
            Log.Information("Version: {version}", Helper.GetVersion());
            
            await DatabaseInitializer.InitializeAsync();

            // Has to be done before the first setting is used
            var settingsService = new SettingsService();
            settingsService.Upgrade();

            new ThemeService().Apply(settingsService.Theme);

            _mainWindow = new MainWindow();

            Helper.SetWindowPosition(_mainWindow);

            _mainWindow.Show();
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "The application could not be started.");
            MessageBox.Show(
                $"The application could not be started: {ex.Message}",
                "Startup error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            Shutdown(-1);
        }
    }


    /// <summary>
    /// Occurs when the window will be closed
    /// </summary>
    /// <param name="sender">The <see cref="App"/></param>
    /// <param name="e">The event arguments</param>
    private void App_OnExit(object sender, ExitEventArgs e)
    {
        Log.Information("Shutdown application.");
        
        Log.CloseAndFlush();
    }
}