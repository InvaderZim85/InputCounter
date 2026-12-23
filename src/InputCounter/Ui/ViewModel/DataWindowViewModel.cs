using CommunityToolkit.Mvvm.ComponentModel;

using InputCounter.Business;
using InputCounter.Common;
using InputCounter.Model;

using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace InputCounter.Ui.ViewModel;

/// <summary>
/// Provides the logic for the <see cref="View.DataWindow"/>
/// </summary>
internal sealed partial class DataWindowViewModel : ViewModelBase
{
    /// <summary>
    /// The instance for the interaction with the data
    /// </summary>
    private readonly InputDataManager _manager = new();

    /// <summary>
    /// Gets or sets the click count.
    /// </summary>
    [ObservableProperty]
    public partial ObservableCollection<KeyboardClickCountDbModel> KeyboardClickCount { get; private set; } = [];

    /// <summary>
    /// Gets or sets the average keyboard click count
    /// </summary>
    [ObservableProperty]
    public partial int AverageKeyboardClickCount { get; set; }

    /// <summary>
    /// Gets or sets the keyboard list
    /// </summary>
    [ObservableProperty]
    public partial ObservableCollection<KeyboardKeyCountDbModel> KeyList { get; private set; } = [];

    /// <summary>
    /// Gets or sets the mouse click count
    /// </summary>
    [ObservableProperty]
    public partial ObservableCollection<MouseClickCountDbModel> MouseClickCount { get; private set; } = [];

    /// <summary>
    /// Gets or sets the average mouse click count
    /// </summary>
    [ObservableProperty] 
    public partial int AverageMouseClickCount { get; set; }

    /// <summary>
    /// Loads the data
    /// </summary>
    public async Task LoadDataAsync()
    {
        var controller = await ShowProgress("Loading", "Please wait while loading the data...");

        try
        {
            KeyboardClickCount = await Helper.ExecuteLoadFuncAsync(_manager.LoadClickCountKeyboardAsync);
            AverageKeyboardClickCount = KeyboardClickCount.Count == 0
                ? 0
                : (int)KeyboardClickCount.Average(a => a.Count);

            KeyList = await Helper.ExecuteLoadFuncAsync(InputDataManager.LoadKeyCountAsync);

            MouseClickCount = await Helper.ExecuteLoadFuncAsync(InputDataManager.LoadClickCountMouseAsync);
            AverageMouseClickCount = MouseClickCount.Count == 0
                ? 0
                : (int)MouseClickCount.Average(a => a.TotalCount);
        }
        catch (Exception ex)
        {
            await ShowErrorAsync(ex);
        }
        finally
        {
            await controller.CloseAsync();
        }
    }
}