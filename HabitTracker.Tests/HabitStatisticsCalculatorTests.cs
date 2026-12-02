using HabitTracker.Logic;
using HabitTracker.Models;

namespace HabitTracker.Tests;

public class HabitStatisticsCalculatorTests
{
    private static readonly DateTime Today = new(2027, 3, 10);

    [Fact]
    public void Calculate_EmptyList_AllZerosNoDivideByZero()
    {
        var stats = HabitStatisticsCalculator.Calculate(Array.Empty<Habit>(), Today);

        Assert.Equal(0, stats.TotalHabits);
        Assert.Equal(0, stats.DoneToday);
        Assert.Equal(0, stats.GoalsReached);
        Assert.Equal(0, stats.AverageProgressPercent);
        Assert.Equal(0, stats.LongestCurrentStreak);
        Assert.Equal(0, stats.LongestEverStreak);
        Assert.Empty(stats.Rows);
    }

    [Fact]
    public void Calculate_MixedHabits_CountsCorrectly()
    {
        var habits = new[]
        {
            TestData.Habit(name: "Вода", goal: 21, current: 7, best: 7, last: Today),
            TestData.Habit(name: "Чтение", goal: 21, current: 21, best: 21, last: Today.AddDays(-1)),
            TestData.Habit(name: "Бег", goal: 21, current: 5, best: 9, last: Today.AddDays(-4)),
        };

        var stats = HabitStatisticsCalculator.Calculate(habits, Today);

        Assert.Equal(3, stats.TotalHabits);
        Assert.Equal(1, stats.DoneToday);
        Assert.Equal(1, stats.GoalsReached);
        Assert.Equal(21, stats.LongestCurrentStreak);
        Assert.Equal(21, stats.LongestEverStreak);
    }

    [Fact]
    public void Calculate_Average_RoundedToOneDecimal()
    {
        var habits = new[]
        {
            TestData.Habit(name: "А", goal: 21, current: 7, last: Today),
            TestData.Habit(name: "Б", goal: 21, current: 0, last: null),
            TestData.Habit(name: "В", goal: 21, current: 0, last: null),
        };

        var stats = HabitStatisticsCalculator.Calculate(habits, Today);

        // (7/21) / 3 * 100 = 11.111... -> 11.1
        Assert.Equal(11.1, stats.AverageProgressPercent, precision: 1);
    }

    [Fact]
    public void Calculate_RowsOrderedByProgressThenName()
    {
        var habits = new[]
        {
            TestData.Habit(name: "Яблоко", goal: 21, current: 7, last: Today),
            TestData.Habit(name: "Апельсин", goal: 21, current: 7, last: Today),
            TestData.Habit(name: "Вода", goal: 21, current: 21, last: Today),
        };

        var stats = HabitStatisticsCalculator.Calculate(habits, Today);

        Assert.Equal(new[] { "Вода", "Апельсин", "Яблоко" }, stats.Rows.Select(r => r.Name));
    }

    [Fact]
    public void Calculate_UnknownKeys_FallBackToDefaults()
    {
        var habits = new[] { TestData.Habit(icon: "???", color: "???") };

        var stats = HabitStatisticsCalculator.Calculate(habits, Today);

        Assert.Equal(HabitIcons.GetGlyph(HabitIcons.Default), stats.Rows[0].Glyph);
        Assert.Equal(HabitColors.GetHex(HabitColors.Default), stats.Rows[0].ColorHex);
    }

    [Fact]
    public void Calculate_LongestEver_TakesBestStreakEvenIfBroken()
    {
        var habits = new[]
        {
            TestData.Habit(current: 3, best: 40, last: Today.AddDays(-10)),
        };

        var stats = HabitStatisticsCalculator.Calculate(habits, Today);

        Assert.Equal(0, stats.LongestCurrentStreak);
        Assert.Equal(40, stats.LongestEverStreak);
    }
}