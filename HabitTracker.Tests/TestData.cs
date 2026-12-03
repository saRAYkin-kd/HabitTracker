using HabitTracker.Models;

namespace HabitTracker.Tests;

// Единое место создания объектов для тестов
public static class TestData
{
    public static Habit Habit(
        string name = "Пить воду",
        int goal = 21,
        int current = 0,
        int best = 0,
        DateTime? last = null,
        string icon = "water",
        string color = "blue")
        => new()
        {
            Name = name,
            GoalDays = goal,
            CurrentStreak = current,
            BestStreak = best,
            LastCompletedDate = last,
            IconKey = icon,
            ColorKey = color,
            CreatedAt = new DateTime(2027, 1, 1)
        };

    public static NewHabit New(
        string name = "Пить воду",
        string description = "",
        string icon = "water",
        string color = "blue",
        int goal = 21)
        => new(name, description, icon, color, goal);
}