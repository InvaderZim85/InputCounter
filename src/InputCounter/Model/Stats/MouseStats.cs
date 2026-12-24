using CommunityToolkit.Mvvm.ComponentModel;

namespace InputCounter.Model.Stats;

/// <summary>
/// Represents mouse input statistics, including aggregate values and separate counts for left and right mouse button activity.
/// </summary>
public sealed partial class MouseStats : CommonStats
{
    /// <summary>
    /// Gets or sets the count of the left mouse button
    /// </summary>
    [ObservableProperty]
    public partial string LeftCount { get; set; } = "/";

    /// <summary>
    /// Gets or sets the count of the right mouse button
    /// </summary>
    [ObservableProperty]
    public partial string RightCount { get; set; } = "/";
    
    /// <summary>
    /// Gets or sets the max. count
    /// </summary>
    [ObservableProperty]
    public partial string MaxCountLeft { get; set; } = "/";

    /// <summary>
    /// Gets or sets the day of the max. left count
    /// </summary>
    [ObservableProperty]
    public partial string MaxCountLeftDay { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the max. count
    /// </summary>
    [ObservableProperty]
    public partial string MaxCountRight { get; set; } = "/";

    /// <summary>
    /// Gets or sets the day of the max. right count
    /// </summary>
    [ObservableProperty]
    public partial string MaxCountRightDay { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the average left count
    /// </summary>
    [ObservableProperty]
    public partial string AverageCountLeft { get; set; } = "/";

    /// <summary>
    /// Gets or sets the average right count
    /// </summary>
    [ObservableProperty]
    public partial string AverageCountRight { get; set; } = "/";
}