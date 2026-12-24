using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InputCounter.Data;
using InputCounter.Model;
using Microsoft.EntityFrameworkCore;

namespace InputCounter.Business;

/// <summary>
/// Provides the functions for the interaction with the input data
/// </summary>
internal class InputDataManager
{
    /// <summary>
    /// Creates database contexts.
    /// </summary>
    private readonly IAppDbContextFactory _dbContextFactory;

    /// <summary>
    /// Creates a new instance of the <see cref="InputDataManager"/>.
    /// </summary>
    /// <param name="dbContextFactory">The database context factory.</param>
    public InputDataManager(IAppDbContextFactory? dbContextFactory = null)
    {
        _dbContextFactory = dbContextFactory ?? new AppDbContextFactory();
    }
    
    /// <summary>
    /// Loads the click count data of the keyboard
    /// </summary>
    /// <returns>The click count data</returns>
    public async Task<List<KeyboardClickCountDbModel>> LoadClickCountKeyboardAsync()
    {
        await using var context = _dbContextFactory.CreateWithoutTracking();
        var data = await context.KeyboardClickCount
            .OrderByDescending(o => o.Day)
            .ToListAsync();

        if (data.Count == 0)
            return data;

        var average = data.Average(a => a.Count);

        // Calculate the diff to the average
        foreach (var entry in data)
            entry.DiffToAverage = CalculateAverage(average, entry.Count);

        return data;
    }

    /// <summary>
    /// Loads the list with the used keys
    /// </summary>
    /// <returns>The list with the used keys</returns>
    public static Task<List<KeyboardKeyCountDbModel>> LoadKeyCountAsync()
    {
        using var context = new AppDbContext(true);
        return context.KeyboardKeyCount
            .OrderByDescending(o => o.KeyCode)
            .ToListAsync();
    }

    /// <summary>
    /// Loads the click count data of the mouse
    /// </summary>
    /// <returns>The click count data</returns>
    public static async Task<List<MouseClickCountDbModel>> LoadClickCountMouseAsync()
    {
        await using var context = new AppDbContext(true);
        var data = await context.MouseClickCount
            .OrderByDescending(o => o.Day)
            .ToListAsync();

        if (data.Count == 0)
            return data;
        
        var average = data.Average(a => a.TotalCount);

        // Calculate the diff to the average
        foreach (var entry in data)
        {
            entry.DiffToAverage = CalculateAverage(average, entry.TotalCount);
        }

        return data;
    }

    /// <summary>
    /// Calculates the difference of the total to the average
    /// </summary>
    /// <param name="average">The average value</param>
    /// <param name="total">The total</param>
    /// <returns>The difference to the average</returns>
    private static double CalculateAverage(double average, int total)
    {
        if (total == 0)
            return 0;

        var valueA = total - average;
        var valueB = (total + average) / 2;
        return valueA / valueB * 100;
    }
}