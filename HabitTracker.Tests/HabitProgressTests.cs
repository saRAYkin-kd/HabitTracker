using HabitTracker.Logic;

namespace HabitTracker.Tests;

public class HabitProgressTests
{
    [Theory]
    [InlineData(0, 21, 0.0)]
    [InlineData(7, 21, 7.0 / 21)]
    [InlineData(21, 21, 1.0)]
    [InlineData(25, 21, 1.0)]     // больше цели — 100 %
    [InlineData(1, 7, 1.0 / 7)]   // минимальная цель
    [InlineData(50, 100, 0.5)]    // максимальная цель
    [InlineData(100, 100, 1.0)]
    public void Progress_ClampedBetweenZeroAndOne(int streak, int goal, double expected)
    {
        Assert.Equal(expected, HabitRules.Progress(streak, goal), precision: 6);
    }

    [Fact]
    public void Progress_ZeroGoal_ReturnsZero()
    {
        Assert.Equal(0, HabitRules.Progress(5, 0));
    }

    [Theory]
    [InlineData(0.0, 0)]
    [InlineData(1.0 / 3, 33)]
    [InlineData(0.5, 50)]
    [InlineData(1.0, 100)]
    public void Percent_RoundsToWholeNumber(double progress, int expected)
    {
        Assert.Equal(expected, HabitRules.Percent(progress));
    }

    [Theory]
    [InlineData(20, 21, false)]
    [InlineData(21, 21, true)]
    [InlineData(25, 21, true)]
    public void IsGoalReached_ComparesWithGoal(int streak, int goal, bool expected)
    {
        Assert.Equal(expected, HabitRules.IsGoalReached(streak, goal));
    }
}