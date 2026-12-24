using CommunityToolkit.Mvvm.ComponentModel;

namespace InputCounter.Model.Stats;

/// <summary>
/// Provides the statistics
/// </summary>
public sealed partial class Statistics : ObservableObject
{
    /// <summary>
    /// Gets or sets the key board statistics
    /// </summary>
    [ObservableProperty]
    public partial KeyboardStats KeyboardStats { get; set; } = new();

    /// <summary>
    /// Gets or sets the mouse statistics
    /// </summary>
    [ObservableProperty]
    public partial MouseStats MouseStats { get; set; } = new();
}