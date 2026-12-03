using HabitTracker.Logic;
using HabitTracker.Models;

namespace HabitTracker.Tests;

// Контрольная таблица сценариев серии S1–S12
public class HabitRulesMarkTests
{
    private static DateTime D(int day, int month, int year = 2027) => new(year, month, day);

    [Fact] // S1
    public void Mark_S1_NullLast_StartsStreak()
    {
        var habit = TestData.Habit(current: 0, best: 0, last: null);

        var outcome = HabitRules.Mark(habit, D(10, 3));

        Assert.Equal(MarkOutcome.Completed, outcome);
        Assert.Equal(1, habit.CurrentStreak);
        Assert.Equal(1, habit.BestStreak);
        Assert.Equal(D(10, 3), habit.LastCompletedDate);
    }

    [Fact] // S2
    public void Mark_S2_Yesterday_IncrementsStreak()
    {
        var habit = TestData.Habit(current: 3, best: 5, last: D(9, 3));

        var outcome = HabitRules.Mark(habit, D(10, 3));

        Assert.Equal(MarkOutcome.Completed, outcome);
        Assert.Equal(4, habit.CurrentStreak);
        Assert.Equal(5, habit.BestStreak);
    }

    [Fact] // S3
    public void Mark_S3_SameDay_ChangesNothing()
    {
        var habit = TestData.Habit(current: 3, best: 5, last: D(10, 3));

        var outcome = HabitRules.Mark(habit, D(10, 3));

        Assert.Equal(MarkOutcome.AlreadyDoneToday, outcome);
        Assert.Equal(3, habit.CurrentStreak);
        Assert.Equal(5, habit.BestStreak);
        Assert.Equal(D(10, 3), habit.LastCompletedDate);
    }

    [Fact] // S4
    public void Mark_S4_Gap_ResetsStreakKeepsBest()
    {
        var habit = TestData.Habit(current: 7, best: 7, last: D(8, 3));

        var outcome = HabitRules.Mark(habit, D(10, 3));

        Assert.Equal(MarkOutcome.Completed, outcome);
        Assert.Equal(1, habit.CurrentStreak);
        Assert.Equal(7, habit.BestStreak);
    }

    [Fact] // S5
    public void Mark_S5_ClockMovedBack_ThrowsAndKeepsData()
    {
        var habit = TestData.Habit(current: 3, best: 5, last: D(11, 3));

        var ex = Assert.Throws<HabitException>(() => HabitRules.Mark(habit, D(10, 3)));

        Assert.Equal(HabitErrorKind.ClockMovedBack, ex.Kind);
        Assert.Equal(3, habit.CurrentStreak);
        Assert.Equal(5, habit.BestStreak);
        Assert.Equal(D(11, 3), habit.LastCompletedDate);
    }

    [Fact] // S6: граница месяца
    public void Mark_S6_MonthBoundary()
    {
        var habit = TestData.Habit(current: 4, best: 5, last: D(31, 1));

        var outcome = HabitRules.Mark(habit, D(1, 2));

        Assert.Equal(MarkOutcome.Completed, outcome);
        Assert.Equal(5, habit.CurrentStreak);
        Assert.Equal(5, habit.BestStreak);
    }

    [Fact] // S7: високосный день
    public void Mark_S7_LeapDay()
    {
        var habit = TestData.Habit(current: 2, best: 5, last: D(28, 2, 2028));

        var outcome = HabitRules.Mark(habit, D(29, 2, 2028));

        Assert.Equal(MarkOutcome.Completed, outcome);
        Assert.Equal(3, habit.CurrentStreak);
        Assert.Equal(5, habit.BestStreak);
    }

    [Fact] // S8
    public void Mark_S8_AfterLeapDay()
    {
        var habit = TestData.Habit(current: 2, best: 5, last: D(29, 2, 2028));

        var outcome = HabitRules.Mark(habit, D(1, 3, 2028));

        Assert.Equal(MarkOutcome.Completed, outcome);
        Assert.Equal(3, habit.CurrentStreak);
        Assert.Equal(5, habit.BestStreak);
    }

    [Fact] // S9: граница года
    public void Mark_S9_YearBoundary_UpdatesBest()
    {
        var habit = TestData.Habit(current: 9, best: 9, last: D(31, 12, 2026));

        var outcome = HabitRules.Mark(habit, D(1, 1, 2027));

        Assert.Equal(MarkOutcome.Completed, outcome);
        Assert.Equal(10, habit.CurrentStreak);
        Assert.Equal(10, habit.BestStreak);
    }

    [Fact] // S10
    public void Mark_S10_ReachesGoal()
    {
        var habit = TestData.Habit(current: 20, best: 20, last: D(9, 3));

        var outcome = HabitRules.Mark(habit, D(10, 3));

        Assert.Equal(MarkOutcome.GoalReached, outcome);
        Assert.Equal(21, habit.CurrentStreak);
        Assert.Equal(21, habit.BestStreak);
    }

    [Fact] // S11
    public void Mark_S11_AboveGoal_IsCompleted()
    {
        var habit = TestData.Habit(current: 21, best: 21, last: D(9, 3));

        var outcome = HabitRules.Mark(habit, D(10, 3));

        Assert.Equal(MarkOutcome.Completed, outcome);
        Assert.Equal(22, habit.CurrentStreak);
        Assert.Equal(22, habit.BestStreak);
    }

    [Fact] // S12: цель 5 дней
    public void Mark_S12_SmallGoal_Reached()
    {
        var habit = TestData.Habit(goal: 5, current: 4, best: 4, last: D(9, 3));

        var outcome = HabitRules.Mark(habit, D(10, 3));

        Assert.Equal(MarkOutcome.GoalReached, outcome);
        Assert.Equal(5, habit.CurrentStreak);
        Assert.Equal(5, habit.BestStreak);
    }

    [Fact]
    public void Mark_TimeOfDayIsIgnored()
    {
        var habit = TestData.Habit(current: 3, best: 5, last: new DateTime(2027, 3, 10, 23, 59, 0));

        var outcome = HabitRules.Mark(habit, new DateTime(2027, 3, 10, 0, 1, 0));

        Assert.Equal(MarkOutcome.AlreadyDoneToday, outcome);
    }

    [Fact]
    public void Mark_NormalizesStoredDateToMidnight()
    {
        var habit = TestData.Habit();

        HabitRules.Mark(habit, new DateTime(2027, 3, 10, 18, 30, 0));

        Assert.Equal(TimeSpan.Zero, habit.LastCompletedDate!.Value.TimeOfDay);
    }
}