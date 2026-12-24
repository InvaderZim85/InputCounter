using Microsoft.EntityFrameworkCore;

using System.Threading.Tasks;

namespace InputCounter.Data;

/// <summary>
/// Initializes the application database.
/// </summary>
internal static class DatabaseInitializer
{
    /// <summary>
    /// Applies database migrations.
    /// </summary>
    /// <returns>The awaitable task.</returns>
    public static async Task InitializeAsync()
    {
        await using var context = new AppDbContext(false);
        await context.Database.MigrateAsync();
    }
}