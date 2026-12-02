using HabitTracker.Logic;
using HabitTracker.Models;

namespace HabitTracker.Tests;

public class HabitSorterTests
{
    private static readonly DateTime Today = new(2027, 3, 10);

    [Fact]
    public void Sort_NotDoneBeforeDone()
    {
        var done = TestData.Habit(name: "А сделанная", current: 9, last: Today);
        var active = TestData.Habit(name: "Я активная", current: 1, last: Today.AddDays(-1));

        var result = HabitSorter.Sort(new[] { done, active }, Today);

        Assert.Equal(new[] { active, done }, result);
    }

    [Fact]
    public void Sort_ByEffectiveStreakDescending()
    {
        var low = TestData.Habit(name: "А", current: 2, last: Today.AddDays(-1));
        var high = TestData.Habit(name: "Б", current: 8, last: Today.AddDays(-1));

        var result = HabitSorter.Sort(new[] { low, high }, Today);

        Assert.Equal(new[] { high, low }, result);
    }

    [Fact]
    public void Sort_SameStreak_ByTitleIgnoringCase()
    {
        var b = TestData.Habit(name: "бег");
        var a = TestData.Habit(name: "Английский");

        var result = HabitSorter.Sort(new[] { b, a }, Today);

        Assert.Equal(new[] { a, b }, result);
    }

    [Fact]
    public void Sort_BrokenStreakCountsAsZero()
    {
        var broken = TestData.Habit(name: "А прервана", current: 10, last: Today.AddDays(-5));
        var fresh = TestData.Habit(name: "Я новая", current: 1, last: Today.AddDays(-1));

        var result = HabitSorter.Sort(new[] { broken, fresh }, Today);

        Assert.Equal(new[] { fresh, broken }, result);
    }

    [Fact]
    public void Sort_DoesNotModifyInput()
    {
        var input = new List<Habit>
        {
            TestData.Habit(name: "Я"),
            TestData.Habit(name: "А"),
        };
        var copy = input.ToList();

        HabitSorter.Sort(input, Today);

        Assert.Equal(copy, input);
    }
}