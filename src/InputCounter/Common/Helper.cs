using InputCounter.Properties;

using Serilog;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;

namespace InputCounter.Common;

/// <summary>
/// Provides several helper functions
/// </summary>
internal static class Helper
{
    /// <summary>
    /// Stores the cached application version string returned by the assembly metadata.
    /// </summary>
    private static string _versionNumber = string.Empty;
    
    /// <summary>
    /// Init the logger
    /// </summary>
    public static void InitLogger()
    {
        Log.Logger = new LoggerConfiguration().WriteTo.File("logs/log_.log", rollingInterval: RollingInterval.Day,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateLogger();
    }

    /// <summary>
    /// Gets the application version from the executing assembly metadata.
    /// </summary>
    /// <return>The cached application version string prefixed with v.</return>
    public static string GetVersion()
    {
        if (!string.IsNullOrEmpty(_versionNumber))
            return _versionNumber;

        _versionNumber = $"v{Assembly.GetExecutingAssembly().GetName().Version}";
        return _versionNumber;
    }

    /// <summary>
    /// Executes the loading function
    /// </summary>
    /// <typeparam name="T">The type of the data</typeparam>
    /// <param name="func">The function</param>
    /// <returns>The collection</returns>
    public static async Task<ObservableCollection<T>> ExecuteLoadFuncAsync<T>(Func<Task<List<T>>> func)
    {
        var tmpData = await func();
        return tmpData.ToObservableCollection();
    }

    /// <summary>
    /// Sets the position of the window
    /// </summary>
    /// <param name="window">The window</param>
    public static void SetWindowPosition(Window window)
    {
        /*
         * Note: We will check the saved screen position before setting it,
         *       because we want to avoid setting the position to an invisible area
         *
         * Example (three displays with 1920x1080 resolution):
         *
         *    +---------+---------+---------+ 0
         *    |         |         |         |
         *    |    L    |    M    |    R    |
         *    |         |         |         |
         *    +---------+---------+---------+ 1080
         *  -1920       0        1920      3840
         *
         */
        var settings = Settings.Default;
        if (!settings.WindowPositionSaved)
            window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        else
        {
            // NOTE: The following code is needed for setups with multiple displays
            switch (settings.WindowPosX)
            {
                // Before we set the window position, let's check if the position is within the visible area
                // Step 1: Check the left (only when the x-position is negative)
                case < 0:
                {
                    // The window was closed when it was on the left screen
                    var left = SystemParameters.VirtualScreenLeft; // the max. left position
                    if (left == 0) // There is no "left display"
                    {
                        window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                        return;
                    }

                    if (settings.WindowPosX < left) // The saved position is outside the visible area
                    {
                        window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                        return;
                    }

                    break;
                }
                case >= 0:
                {
                    // Now we will check the right
                    var right = SystemParameters.VirtualScreenWidth - (SystemParameters.VirtualScreenLeft < 0
                        ? SystemParameters.VirtualScreenLeft * -1
                        : 0);
                    if (settings.WindowPosX > right) // The saved position is outside the visible area
                    {
                        window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                        return;
                    }

                    break;
                }
            }

            // Now check the height. The height does not change so quickly,
            // but to be on the safe side we will check it as well.
            var height = SystemParameters.VirtualScreenHeight;
            if (settings.WindowPosY > height)
            {
                window.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                return;
            }

            // The checks were successful, so set the saved position
            window.WindowStartupLocation = WindowStartupLocation.Manual;
            window.Left = settings.WindowPosX;
            window.Top = settings.WindowPosY;
        }
    }

    /// <summary>
    /// Saves the window position
    /// </summary>
    /// <param name="window">The window</param>
    public static void SaveWindowPosition(Window window)
    {
        Settings.Default.WindowPosX = window.Left;
        Settings.Default.WindowPosY = window.Top;
        Settings.Default.WindowPositionSaved = true;
        Settings.Default.Save();
    }
    
    /// <summary>
    /// Opens the specified URL using the operating system's default handler.
    /// </summary>
    /// <param name="url">The URL to open. If null, empty, or whitespace, no action is taken.</param>
    public static void OpenUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return;

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "Can't open URL '{url}'.", url);
        }
        
    }
}