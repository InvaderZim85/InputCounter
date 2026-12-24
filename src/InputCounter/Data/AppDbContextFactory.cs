namespace InputCounter.Data;

/// <summary>
/// Creates application database contexts.
/// </summary>
internal sealed class AppDbContextFactory : IAppDbContextFactory
{
    /// <inheritdoc />
    public AppDbContext Create()
    {
        return new AppDbContext();
    }

    /// <inheritdoc />
    public AppDbContext CreateWithoutTracking()
    {
        return new AppDbContext(true);
    }
}