using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using InputCounter.Common.Enums;
using InputCounter.Model;
using InputCounter.Model.Stats;
using Microsoft.EntityFrameworkCore;

using System.Collections.Generic;
using System.Threading;
using System.Windows.Automation.Peers;

using ZimLabs.CoreLib;

namespace InputCounter.Data;

/// <summary>
/// Provides the functions for the interaction with the "database"
/// </summary>
/// <param name="disableTracking"><see langword="true"/> to disable the tracking, otherwise <see langword="false"/>.</param>
internal sealed class AppDbContext(bool disableTracking = false) : DbContext
{
    #region DbSets
    /// <summary>
    /// Gets or sets the keyboard click count table
    /// </summary>
    public DbSet<KeyboardClickCountDbModel> KeyboardClickCount => Set<KeyboardClickCountDbModel>();

    /// <summary>
    /// Gets or sets the keyboard key count table
    /// </summary>
    public DbSet<KeyboardKeyCountDbModel> KeyboardKeyCount => Set<KeyboardKeyCountDbModel>();

    /// <summary>
    /// Gets or sets the mouse click count table
    /// </summary>
    public DbSet<MouseClickCountDbModel> MouseClickCount => Set<MouseClickCountDbModel>();
    #endregion

    #region Keyboard
    /// <summary>
    /// Prepares the key count table an adds an empty entry for all missing days
    /// </summary>
    /// <returns>The awaitable task</returns>
    public async Task PrepareKeyCountTableAsync()
    {
        // Check if the table contains any data
        if (!await KeyboardClickCount.AsNoTracking().AnyAsync())
            return;

        var minDate = await KeyboardClickCount.AsNoTracking().MinAsync(m => m.Day);
        var maxDate = await KeyboardClickCount.AsNoTracking().MaxAsync(m => m.Day);

        // Skip the stuff if the dates are equal
        if (minDate.Date == maxDate.Date) 
            return;

        var tmpDate = minDate.Date;
        var tmpList = await KeyboardClickCount.AsNoTracking().Select(s => s.Day.Date).ToListAsync();

        var hasChanges = false;
        while (tmpDate < maxDate)
        {
            // Check if an entry exists with the day
            if (tmpList.Any(a => a == tmpDate.Date))
            {
                // An entry exists, skip the entry
                tmpDate = tmpDate.AddDays(1);
                continue;
            }

            if (!hasChanges)
                hasChanges = true;

            // Add a new "empty" entry
            await KeyboardClickCount.AddAsync(new KeyboardClickCountDbModel
            {
                Day = tmpDate.Date,
                Count = 0
            });

            // Add a new day
            tmpDate = tmpDate.AddDays(1);
        }

        if (hasChanges)
            await SaveChangesAsync();
    }

    /// <summary>
    /// Adds a new key
    /// </summary>
    /// <param name="key">The key which should be added</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The awaitable task</returns>
    public async Task InsertKeyAsync(Key key, CancellationToken cancellationToken)
    {
        var today = DateTime.Today;
        // Update the key count
        var countEntry = await KeyboardClickCount.FirstOrDefaultAsync(f => f.Day == today, cancellationToken);
        if (countEntry == null)
        {
            KeyboardClickCount.Add(new KeyboardClickCountDbModel
            {
                Day = today,
                Count = 1
            });
        }
        else
        {
            countEntry.Count++;
        }

        // Update the key list
        var keyEntry = await KeyboardKeyCount.FirstOrDefaultAsync(f => f.KeyCode == (int)key, cancellationToken);
        if (keyEntry == null)
        {
            KeyboardKeyCount.Add(new KeyboardKeyCountDbModel
            {
                KeyCode = (int)key,
                Key = key.ToString(),
                Count = 1
            });
        }
        else
        {
            keyEntry.Count++;
        }

        await SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Adds multiple keys in a single batch.
    /// </summary>
    /// <param name="keys">The keys which should be added.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The awaitable task.</returns>
    public async Task InsertKeysAsync(IReadOnlyCollection<Key> keys, CancellationToken cancellationToken)
    {
        if (keys.Count == 0)
            return;

        var today = DateTime.Today;

        // Update the daily keyboard count
        var countEntry = await KeyboardClickCount
            .FirstOrDefaultAsync(f => f.Day == today, cancellationToken)
            .ConfigureAwait(false);

        if (countEntry is null)
        {
            KeyboardClickCount.Add(new KeyboardClickCountDbModel
            {
                Day = today,
                Count = keys.Count
            });
        }
        else
            countEntry.Count += keys.Count;
        
        // Update the key-specific counts
        var groupedKeys = keys
            .GroupBy(key => key)
            .Select(group => new
            {
                group.Key,
                KeyCode = (int)group.Key,
                Count = group.Count()
            })
            .ToList();

        var keyCodes = groupedKeys.Select(s => s.KeyCode).ToHashSet();

        var existingKeyEntries = await KeyboardKeyCount
            .Where(w => keyCodes.Contains(w.KeyCode))
            .ToDictionaryAsync(entry => entry.KeyCode, cancellationToken)
            .ConfigureAwait(false);

        foreach (var groupedKey in groupedKeys)
        {
            if (!existingKeyEntries.TryGetValue(groupedKey.KeyCode, out var keyEntry))
            {
                KeyboardKeyCount.Add(new KeyboardKeyCountDbModel
                {
                    KeyCode = groupedKey.KeyCode,
                    Key = groupedKey.Key.ToString(),
                    Count = groupedKey.Count
                });
            }
            else
                keyEntry.Count += groupedKey.Count;
        }

        await SaveChangesAsync(cancellationToken).ConfigureAwait(false);

    }
    #endregion

    #region Mouse
    /// <summary>
    /// Prepares the mouse count table an adds an empty entry for all missing days
    /// </summary>
    /// <returns>The awaitable task</returns>
    public async Task PrepareMouseCountTableAsync()
    {
        // Check if the table contains any data
        if (!await MouseClickCount.AsNoTracking().AnyAsync())
            return;

        var minDate = await MouseClickCount.AsNoTracking().MinAsync(m => m.Day);
        var maxDate = await MouseClickCount.AsNoTracking().MaxAsync(m => m.Day);

        // Skip the stuff if the dates are equal
        if (minDate.Date == maxDate.Date)
            return;

        var tmpDate = minDate.Date;
        var tmpList = await MouseClickCount.AsNoTracking().Select(s => s.Day.Date).ToListAsync();

        var hasChanges = false;
        while (tmpDate < maxDate)
        {
            // Check if an entry exists with the day
            if (tmpList.Any(a => a == tmpDate.Date))
            {
                // An entry exists, skip the entry
                tmpDate = tmpDate.AddDays(1);
                continue;
            }

            if (!hasChanges)
                hasChanges = true;

            // Add a new "empty" entry
            await MouseClickCount.AddAsync(new MouseClickCountDbModel
            {
                Day = tmpDate.Date,
                LeftCount = 0,
                RightCount = 0
            });

            // Add a new day
            tmpDate = tmpDate.AddDays(1);
        }

        if (hasChanges)
            await SaveChangesAsync();
    }

    /// <summary>
    /// Adds a mouse message
    /// </summary>
    /// <param name="message">The message</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The awaitable task</returns>
    public async Task InsertMouseActionAsync(MouseActionType message, CancellationToken cancellationToken)
    {
        var today = DateTime.Today;
        
        var entry = await MouseClickCount.FirstOrDefaultAsync(f => f.Day == today, cancellationToken);
        if (entry == null)
        {
            MouseClickCount.Add(new MouseClickCountDbModel
            {
                Day = today,
                LeftCount = message == MouseActionType.LeftButtonDown ? 1 : 0,
                RightCount = message == MouseActionType.RightButtonDown ? 1 : 0
            });
        }
        else
        {
            switch (message)
            {
                case MouseActionType.LeftButtonDown:
                    entry.LeftCount++;
                    break;
                case MouseActionType.RightButtonDown:
                    entry.RightCount++;
                    break;
            }
        }

        await SaveChangesAsync(cancellationToken);
    }
    
    /// <summary>
    /// Adds multiple mouse actions in a single batch.
    /// </summary>
    /// <param name="messages">The mouse actions which should be added.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The awaitable task.</returns>
    public async Task InsertMouseActionsAsync(IReadOnlyCollection<MouseActionType> messages, CancellationToken cancellationToken)
    {
        if (messages.Count == 0)
            return;

        var today = DateTime.Today;

        var leftCount = messages.Count(c => c == MouseActionType.LeftButtonDown);
        var rightCount = messages.Count(c => c == MouseActionType.RightButtonDown);

        if (leftCount == 0 && rightCount == 0)
            return;

        var entry = await MouseClickCount.FirstOrDefaultAsync(f => f.Day == today, cancellationToken)
            .ConfigureAwait(false);

        if (entry == null)
        {
            MouseClickCount.Add(new MouseClickCountDbModel
            {
                Day = today,
                LeftCount = leftCount,
                RightCount = rightCount
            });
        }
        else
        {
            entry.LeftCount += leftCount;
            entry.RightCount += rightCount;
        }

        await SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
    #endregion

    #region Statistics
    /// <summary>
    /// Loads the count for the desired type and date
    /// </summary>
    /// <param name="type">The type</param>
    /// <param name="dateType">The date</param>
    /// <returns>The count</returns>
    public Task<int> LoadCountAsync(StatisticType type, DateType dateType)
    {
        var date = dateType == DateType.Today ? DateTime.Now.Date : DateTime.Now.AddDays(-1).Date;

        var count = type == StatisticType.Keyboard
            ? KeyboardClickCount.AsNoTracking().Where(w => w.Day.Date == date.Date).SumAsync(s => s.Count)
            : MouseClickCount.AsNoTracking().Where(w => w.Day.Date == date.Date)
                .SumAsync(s => s.LeftCount + s.RightCount);

        return count;
    }

    /// <summary>
    /// Loads the mouse count of the desired date
    /// </summary>
    /// <param name="dateType">The date type</param>
    /// <returns>The values</returns>
    public async Task<(int LeftCount, int RightCount)> LoadMouseCountAsync(DateType dateType)
    {
        var date = dateType == DateType.Today ? DateTime.Now.Date : DateTime.Now.AddDays(-1).Date;

        var values = await MouseClickCount.FirstOrDefaultAsync(f => f.Day.Date == date.Date);
        return values == null ? (0, 0) : (values.LeftCount, values.RightCount);
    }

    /// <summary>
    /// Loads the statistics
    /// </summary>
    /// <returns>The statistics</returns>
    public async Task<Statistics> LoadStatisticsAsync()
    {
        var result = new Statistics();

        if (await KeyboardClickCount.AnyAsync() && await KeyboardKeyCount.AnyAsync())
        {
            // Day range
            var minDate = await KeyboardClickCount.AsNoTracking().MinAsync(m => m.Day);
            var maxDate = await KeyboardClickCount.AsNoTracking().MaxAsync(m => m.Day);
            var dayRange = (maxDate - minDate).TotalDays + 1;
            result.KeyboardStats.DateRange = $"{minDate:dd.MM.yyyy} - {maxDate:dd.MM.yyyy} - {dayRange:N0} day(s)";

            var totalCount = await KeyboardClickCount.AsNoTracking().SumAsync(s => s.Count);

            var maxEntry =
                await KeyboardClickCount.AsNoTracking().OrderByDescending(o => o.Count).FirstOrDefaultAsync() ??
                new KeyboardClickCountDbModel();
            var average = await KeyboardClickCount.AsNoTracking().AverageAsync(a => a.Count);

            result.KeyboardStats.MaxCount = $"{maxEntry.Count:N0} - {maxEntry.Day:dd.MM.yyyy}";
            result.KeyboardStats.AverageCount = average.ToString("N0");
            result.KeyboardStats.TotalCount = totalCount.ToString("N0");
        }

        if (await KeyboardKeyCount.AnyAsync())
        {
            var mostUsedKey = await KeyboardKeyCount.AsNoTracking().OrderByDescending(o => o.Count).FirstOrDefaultAsync() ??
                              new KeyboardKeyCountDbModel();
            var leastUsedKey = await KeyboardKeyCount.AsNoTracking().OrderBy(o => o.Count).FirstOrDefaultAsync() ??
                               new KeyboardKeyCountDbModel();

            result.KeyboardStats.MostUsedKey = $"{mostUsedKey.Key} - {mostUsedKey.Count:N0}";
            result.KeyboardStats.LeastUsedKey = $"{leastUsedKey.Key} - {leastUsedKey.Count:N0}";
        }

        if (await MouseClickCount.AnyAsync())
        {
            var tmpMouseClicks = await MouseClickCount.AsNoTracking().ToListAsync();

            // Day range
            var minDate = tmpMouseClicks.Min(m => m.Day);
            var maxDate = tmpMouseClicks.Max(m => m.Day);
            var dayRange = (maxDate - minDate).TotalDays + 1;
            result.MouseStats.DateRange = $"{minDate:dd.MM.yyyy} - {maxDate:dd.MM.yyyy} - {dayRange:N0} day(s)";

            // Max values
            var maxEntryTotal = tmpMouseClicks.MaxBy(m => m.TotalCount) ?? new MouseClickCountDbModel();
            var maxEntryLeft = tmpMouseClicks.MaxBy(m => m.LeftCount) ?? new MouseClickCountDbModel();
            var maxEntryRight = tmpMouseClicks.MaxBy(m => m.RightCount) ?? new MouseClickCountDbModel();

            result.MouseStats.MaxCount = $"{maxEntryTotal.TotalCount:N0} - {maxEntryTotal.Day:dd.MM.yyyy}";
            result.MouseStats.MaxCountLeft = $"{maxEntryLeft.LeftCount:N0} - {maxEntryLeft.Day:dd.MM.yyyy}";
            result.MouseStats.MaxCountRight = $"{maxEntryRight.RightCount:N0} - {maxEntryRight.Day:dd.MM.yyyy}";

            // Average values
            var averageTotal = tmpMouseClicks.Average(a => a.TotalCount);
            var averageLeft = tmpMouseClicks.Average(a => a.LeftCount);
            var averageRight = tmpMouseClicks.Average(a => a.RightCount);

            result.MouseStats.AverageCount = averageTotal.ToString("N0");
            result.MouseStats.AverageCountLeft = averageLeft.ToString("N0");
            result.MouseStats.AverageCountRight = averageRight.ToString("N0");

            // Total values
            var total = tmpMouseClicks.Sum(s => s.TotalCount);
            var totalRight = tmpMouseClicks.Sum(s => s.RightCount);
            var totalLeft = tmpMouseClicks.Sum(s => s.LeftCount);

            result.MouseStats.TotalCount = total.ToString("N0");
            result.MouseStats.RightCount = totalRight.ToString("N0");
            result.MouseStats.LeftCount = totalLeft.ToString("N0");
        }

        return result;
    }
    #endregion

    /// <summary>
    /// Occurs when the context is configuring
    /// </summary>
    /// <param name="optionsBuilder">The options builder</param>
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source = {Path.Combine(Core.GetBaseDirPath(), "InputCountDatabase.db")}");

        if (disableTracking)
            optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
    }

    /// <summary>
    /// Occurs when the models will be created
    /// </summary>
    /// <param name="modelBuilder">The model builder</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<KeyboardClickCountDbModel>().HasIndex(h => h.Day).IsUnique();
        modelBuilder.Entity<KeyboardKeyCountDbModel>().HasIndex(h => h.KeyCode).IsUnique();
        modelBuilder.Entity<MouseClickCountDbModel>().HasIndex(h => h.Day).IsUnique();
    }
}