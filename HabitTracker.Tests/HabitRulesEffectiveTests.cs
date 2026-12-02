using HabitTracker.Logic;

namespace HabitTracker.Tests;

// Таблица эффективной серии E1–E5, today = 10.03
public class HabitRulesEffectiveTests
{
    private static readonly DateTime Today = new(2027, 3, 10);

    [Fact] // E1
    public void Effective_E1_NoMarks_Zero()
    {
        var habit = TestData.Habit(current: 0, last: null);
        Assert.Equal(0, HabitRules.EffectiveStreak(habit, Today));
        Assert.False(HabitRules.IsStreakBroken(habit, Today));
    }

    [Fact] // E2
    public void Effective_E2_DoneToday_ShowsCurrent()
    {
        var habit = TestData.Habit(current: 5, last: new DateTime(2027, 3, 10));
        Assert.Equal(5, HabitRules.EffectiveStreak(habit, Today));
        Assert.False(HabitRules.IsStreakBroken(habit, Today));
        Assert.True(HabitRules.IsDoneToday(habit, Today));
    }

    [Fact] // E3
    public void Effective_E3_DoneYesterday_ShowsCurrent()
    {
        var habit = TestData.Habit(current: 5, last: new DateTime(2027, 3, 9));
        Assert.Equal(5, HabitRules.EffectiveStreak(habit, Today));
        Assert.False(HabitRules.IsStreakBroken(habit, Today));
        Assert.False(HabitRules.IsDoneToday(habit, Today));
    }

    [Fact] // E4
    public void Effective_E4_OneDayGap_BrokenZero()
    {
        var habit = TestData.Habit(current: 5, last: new DateTime(2027, 3, 8));
        Assert.Equal(0, HabitRules.EffectiveStreak(habit, Today));
        Assert.True(HabitRules.IsStreakBroken(habit, Today));
    }

    [Fact] // E5
    public void Effective_E5_LongGap_BrokenZero()
    {
        var habit = TestData.Habit(current: 12, last: new DateTime(2027, 1, 1));
        Assert.Equal(0, HabitRules.EffectiveStreak(habit, Today));
        Assert.True(HabitRules.IsStreakBroken(habit, Today));
    }

    [Fact]
    public void Effective_FutureLast_ShowsCurrentNotBroken()
    {
        var habit = TestData.Habit(current: 3, last: new DateTime(2027, 3, 11));
        Assert.Equal(3, HabitRules.EffectiveStreak(habit, Today));
        Assert.False(HabitRules.IsStreakBroken(habit, Today));
    }
}