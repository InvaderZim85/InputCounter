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
    /// Gets or sets the average count
    /// </summary>
    [ObservableProperty]
    public partial string AverageCount { get; set; } = "/";

    /// <summary>
    /// Gets or sets the date range
    /// </summary>
    [ObservableProperty]
    public partial string DateRange { get; set; } = string.Empty;
}