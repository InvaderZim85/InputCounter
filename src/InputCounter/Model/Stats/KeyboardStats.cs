using CommunityToolkit.Mvvm.ComponentModel;

namespace InputCounter.Model.Stats;

/// <summary>
/// Provides the keyboard stats
/// </summary>
public sealed partial class KeyboardStats : CommonStats
{
    /// <summary>
    /// Gets or sets the most used key
    /// </summary>
    [ObservableProperty]
    public partial string MostUsedKey { get; set; } = "/";

    /// <summary>
    /// Gets or sets the least used key
    /// </summary>
    [ObservableProperty]
    public partial string LeastUsedKey { get; set; } = "/";
}