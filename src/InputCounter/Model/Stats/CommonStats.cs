using CommunityToolkit.Mvvm.ComponentModel;

namespace InputCounter.Model.Stats;

/// <summary>
/// Represents the common statistics
/// </summary>
public partial class CommonStats : ObservableObject
{
    /// <summary>
    /// Gets or sets the total count
    /// </summary>
    [ObservableProperty]
    public partial string TotalCount { get; set; } = "/";

    /// <summary>
    /// Gets or sets the max. count
    /// </summary>
    [ObservableProperty]
    public partial string MaxCount { get; set; } = "/";

    /// <summary>
    /// Gets or sets the day of the max. count
    /// </summary>
    [ObservableProperty]
    public partial string MaxCountDay { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the average count
    /// </summary>
    [ObservableProperty]
    public partial string AverageCount { get; set; } = "/";

    /// <summary>
    /// Gets or sets the date range
    /// </summary>
    [ObservableProperty]
    public partial string DateRange { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the number of days of the date range
    /// </summary>
    [ObservableProperty]
    public partial string DayCount { get; set; } = string.Empty;
}