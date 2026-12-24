namespace InputCounter.Data;

/// <summary>
/// Creates application database contexts.
/// </summary>
internal interface IAppDbContextFactory
{
    /// <summary>
    /// Creates a new application database context.
    /// </summary>
    /// <returns>The created database context.</returns>
    AppDbContext Create();

    /// <summary>
    /// Creates a new application database context with change tracking disabled.
    /// </summary>
    /// <returns>The created database context with tracking disabled.</returns>
    AppDbContext CreateWithoutTracking();
}