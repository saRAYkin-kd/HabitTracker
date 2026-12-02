using HabitTracker.Models;

namespace HabitTracker.Logic;

public static class HabitSorter
{
    // Невыполненные сегодня раньше (по убыванию серии, затем по названию),
    // выполненные сегодня — в конце.
    public static IReadOnlyList<Habit> Sort(IEnumerable<Habit> habits, DateTime today)
    {
        ArgumentNullException.ThrowIfNull(habits);

        return habits
            .OrderBy(h => HabitRules.IsDoneToday(h, today))
            .ThenByDescending(h => HabitRules.EffectiveStreak(h, today))
            .ThenBy(h => h.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}