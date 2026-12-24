using FluentAssertions;

using InputCounter.Common.Enums;

using Microsoft.EntityFrameworkCore;

namespace InputCounter.Tests.Data;

public sealed class AppDbContextMouseBatchTests : SqliteTestBase
{
    [Fact]
    public async Task InsertMouseActionsAsync_ShouldCreateDailyMouseCount()
    {
        // Arrange
        await using var context = CreateContext();

        var actions = new[]
        {
            MouseActionType.LeftButtonDown,
            MouseActionType.LeftButtonDown,
            MouseActionType.RightButtonDown
        };

        // Act
        await context.InsertMouseActionsAsync(actions, CancellationToken.None);

        // Assert
        var entry = await context.MouseClickCount.SingleAsync();

        entry.Day.Should().Be(DateTime.Today);
        entry.LeftCount.Should().Be(2);
        entry.RightCount.Should().Be(1);
    }

    [Fact]
    public async Task InsertMouseActionsAsync_ShouldIncreaseExistingDailyMouseCount()
    {
        // Arrange
        await using var context = CreateContext();

        await context.InsertMouseActionsAsync(
            new[]
            {
                MouseActionType.LeftButtonDown,
                MouseActionType.RightButtonDown
            },
            CancellationToken.None);

        // Act
        await context.InsertMouseActionsAsync(
            new[]
            {
                MouseActionType.LeftButtonDown,
                MouseActionType.LeftButtonDown,
                MouseActionType.RightButtonDown
            },
            CancellationToken.None);

        // Assert
        var entry = await context.MouseClickCount.SingleAsync();

        entry.LeftCount.Should().Be(3);
        entry.RightCount.Should().Be(2);
        entry.TotalCount.Should().Be(5);
    }

    [Fact]
    public async Task InsertMouseActionsAsync_ShouldDoNothing_WhenInputIsEmpty()
    {
        // Arrange
        await using var context = CreateContext();

        // Act
        await context.InsertMouseActionsAsync(Array.Empty<MouseActionType>(), CancellationToken.None);

        // Assert
        var entryExists = await context.MouseClickCount.AnyAsync();

        entryExists.Should().BeFalse();
    }

    [Fact]
    public async Task InsertMouseActionsAsync_ShouldIgnoreUnsupportedMouseActions()
    {
        // Arrange
        await using var context = CreateContext();

        var actions = new[]
        {
            MouseActionType.LeftButtonDown,
            MouseActionType.RightButtonDown,
            MouseActionType.LeftButtonUp,
            MouseActionType.RightButtonUp
        };

        // Act
        await context.InsertMouseActionsAsync(actions, CancellationToken.None);

        // Assert
        var entry = await context.MouseClickCount.SingleAsync();

        entry.LeftCount.Should().Be(1);
        entry.RightCount.Should().Be(1);
    }
}
