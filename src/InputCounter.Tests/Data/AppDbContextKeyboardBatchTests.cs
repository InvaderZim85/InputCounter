using FluentAssertions;

using Microsoft.EntityFrameworkCore;

using System.Windows.Input;

namespace InputCounter.Tests.Data;

public sealed class AppDbContextKeyboardBatchTests : SqliteTestBase
{
    [Fact]
    public async Task InsertKeysAsync_ShouldCreateDailyKeyboardCount()
    {
        // Arrange
        await using var context = CreateContext();

        var keys = new[]
        {
            Key.A,
            Key.B,
            Key.C
        };

        // Act
        await context.InsertKeysAsync(keys, CancellationToken.None);

        // Assert
        var today = DateTime.Today;
        var dailyCount = await context.KeyboardClickCount.SingleAsync();

        dailyCount.Day.Should().Be(today);
        dailyCount.Count.Should().Be(3);
    }

    [Fact]
    public async Task InsertKeysAsync_ShouldIncreaseExistingDailyKeyboardCount()
    {
        // Arrange
        await using var context = CreateContext();

        await context.InsertKeysAsync(new[] { Key.A, Key.B }, CancellationToken.None);

        // Act
        await context.InsertKeysAsync(new[] { Key.C, Key.D, Key.E }, CancellationToken.None);

        // Assert
        var dailyCount = await context.KeyboardClickCount.SingleAsync();

        dailyCount.Count.Should().Be(5);
    }

    [Fact]
    public async Task InsertKeysAsync_ShouldCreateGroupedKeyCounts()
    {
        // Arrange
        await using var context = CreateContext();

        var keys = new[]
        {
            Key.A,
            Key.A,
            Key.A,
            Key.B,
            Key.B,
            Key.C
        };

        // Act
        await context.InsertKeysAsync(keys, CancellationToken.None);

        // Assert
        var keyCounts = await context.KeyboardKeyCount.ToListAsync();

        keyCounts.Should().ContainSingle(s => s.KeyCode == (int)Key.A && s.Count == 3);
        keyCounts.Should().ContainSingle(s => s.KeyCode == (int)Key.B && s.Count == 2);
        keyCounts.Should().ContainSingle(s => s.KeyCode == (int)Key.C && s.Count == 1);
    }

    [Fact]
    public async Task InsertKeysAsync_ShouldIncreaseExistingGroupedKeyCounts()
    {
        // Arrange
        await using var context = CreateContext();

        await context.InsertKeysAsync(new[] { Key.A, Key.A, Key.B }, CancellationToken.None);

        // Act
        await context.InsertKeysAsync(new[] { Key.A, Key.B, Key.B, Key.C }, CancellationToken.None);

        // Assert
        var keyCounts = await context.KeyboardKeyCount.ToListAsync();

        keyCounts.Should().ContainSingle(s => s.KeyCode == (int)Key.A && s.Count == 3);
        keyCounts.Should().ContainSingle(s => s.KeyCode == (int)Key.B && s.Count == 3);
        keyCounts.Should().ContainSingle(s => s.KeyCode == (int)Key.C && s.Count == 1);
    }

    [Fact]
    public async Task InsertKeysAsync_ShouldDoNothing_WhenInputIsEmpty()
    {
        // Arrange
        await using var context = CreateContext();

        // Act
        await context.InsertKeysAsync(Array.Empty<Key>(), CancellationToken.None);

        // Assert
        var dailyCountExists = await context.KeyboardClickCount.AnyAsync();
        var keyCountExists = await context.KeyboardKeyCount.AnyAsync();

        dailyCountExists.Should().BeFalse();
        keyCountExists.Should().BeFalse();
    }
}
