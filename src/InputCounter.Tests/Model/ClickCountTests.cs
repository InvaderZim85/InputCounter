using FluentAssertions;

using InputCounter.Model;

namespace InputCounter.Tests.Model;

public sealed class ClickCountTests
{
    [Fact]
    public void TodayKeyboardComplete_ShouldReturnPlainCount_WhenPreviousKeyboardIsZero()
    {
        // Arrange
        var clickCount = new ClickCount
        {
            TodayKeyboard = 42,
            PreviousKeyboard = 0
        };

        // Act
        var result = clickCount.TodayKeyboardComplete;

        // Assert
        result.Should().Be("42");
    }

    [Fact]
    public void TodayKeyboardComplete_ShouldReturnCountWithPercentage_WhenPreviousKeyboardIsGreaterThanZero()
    {
        // Arrange
        var clickCount = new ClickCount
        {
            TodayKeyboard = 50,
            PreviousKeyboard = 100
        };

        // Act
        var result = clickCount.TodayKeyboardComplete;

        // Assert
        result.Should().Contain("50");
        result.Should().Contain("50");
        result.Should().Contain("%");
    }

    [Fact]
    public void PercentageKeyboard_ShouldReturnZero_WhenTodayIsGreaterThanPrevious()
    {
        // Arrange
        var clickCount = new ClickCount
        {
            TodayKeyboard = 150,
            PreviousKeyboard = 100
        };

        // Act
        var result = clickCount.PercentageKeyboard;

        // Assert
        result.Should().Be(0);
    }

    [Fact]
    public void PercentageKeyboard_ShouldReturnExpectedPercentage_WhenTodayIsLowerThanPrevious()
    {
        // Arrange
        var clickCount = new ClickCount
        {
            TodayKeyboard = 25,
            PreviousKeyboard = 100
        };

        // Act
        var result = clickCount.PercentageKeyboard;

        // Assert
        result.Should().Be(25);
    }

    [Fact]
    public void TodayMouse_ShouldReturnLeftAndRightSum()
    {
        // Arrange
        var clickCount = new ClickCount
        {
            TodayMouseLeft = 10,
            TodayMouseRight = 5
        };

        // Act
        var result = clickCount.TodayMouse;

        // Assert
        result.Should().Be(15);
    }

    [Fact]
    public void PreviousMouse_ShouldReturnLeftAndRightSum()
    {
        // Arrange
        var clickCount = new ClickCount
        {
            PreviousMouseLeft = 20,
            PreviousMouseRight = 7
        };

        // Act
        var result = clickCount.PreviousMouse;

        // Assert
        result.Should().Be(27);
    }

    [Fact]
    public void TodayMouseComplete_ShouldReturnPlainMouseCount_WhenPreviousMouseIsZero()
    {
        // Arrange
        var clickCount = new ClickCount
        {
            TodayMouseLeft = 3,
            TodayMouseRight = 2,
            PreviousMouseLeft = 0,
            PreviousMouseRight = 0
        };

        // Act
        var result = clickCount.TodayMouseComplete;

        // Assert
        result.Should().Contain("5");
        result.Should().Contain("L:");
        result.Should().Contain("R:");
        result.Should().NotContain("%");
    }

    [Fact]
    public void TodayMouseComplete_ShouldReturnMouseCountWithPercentage_WhenPreviousMouseIsGreaterThanZero()
    {
        // Arrange
        var clickCount = new ClickCount
        {
            TodayMouseLeft = 20,
            TodayMouseRight = 30,
            PreviousMouseLeft = 50,
            PreviousMouseRight = 50
        };

        // Act
        var result = clickCount.TodayMouseComplete;

        // Assert
        result.Should().Contain("50");
        result.Should().Contain("%");
    }

    [Fact]
    public void PercentageKeyboardText_ShouldBeEmpty_WhenPreviousKeyboardIsZero()
    {
        // Arrange
        var clickCount = new ClickCount
        {
            TodayKeyboard = 42,
            PreviousKeyboard = 0
        };

        // Act
        var result = clickCount.PercentageKeyboardText;

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public void PercentageKeyboardText_ShouldExceedOneHundred_WhenTodayIsGreaterThanPrevious()
    {
        // Arrange
        var clickCount = new ClickCount
        {
            TodayKeyboard = 150,
            PreviousKeyboard = 100
        };

        // Act
        var result = clickCount.PercentageKeyboardText;

        // Assert
        result.Should().StartWith("150").And.EndWith("%");
    }

    [Fact]
    public void PercentageMouseText_ShouldExceedOneHundred_WhenTodayIsGreaterThanPrevious()
    {
        // Arrange
        var clickCount = new ClickCount
        {
            TodayMouseLeft = 100,
            TodayMouseRight = 50,
            PreviousMouseLeft = 60,
            PreviousMouseRight = 40
        };

        // Act
        var result = clickCount.PercentageMouseText;

        // Assert
        result.Should().StartWith("150").And.EndWith("%");
    }

    [Fact]
    public void TodayMouseButtons_ShouldContainLeftAndRightCount()
    {
        // Arrange
        var clickCount = new ClickCount
        {
            TodayMouseLeft = 3,
            TodayMouseRight = 2
        };

        // Act
        var result = clickCount.TodayMouseButtons;

        // Assert
        result.Should().Be("L: 3, R: 2");
    }
}
