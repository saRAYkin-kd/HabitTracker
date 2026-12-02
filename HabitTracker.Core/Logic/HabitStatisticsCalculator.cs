using HabitTracker.Models;

namespace HabitTracker.Logic;

public static class HabitStatisticsCalculator
{
    public static HabitStatistics Calculate(IEnumerable<Habit> habits, DateTime today)
    {
        ArgumentNullException.ThrowIfNull(habits);
        var list = habits.ToList();

        var rows = list
            .Select(h =>
            {
                int streak = HabitRules.EffectiveStreak(h, today);
                double progress = HabitRules.Progress(streak, h.GoalDays);

                return new HabitProgressRow(
                    Id: h.Id,
                    Name: h.Name,
                    Glyph: HabitIcons.GetGlyph(h.IconKey),
                    ColorHex: HabitColors.GetHex(h.ColorKey),
                    EffectiveStreak: streak,
                    GoalDays: h.GoalDays,
                    Progress: progress,
                    IsDoneToday: HabitRules.IsDoneToday(h, today),
                    IsGoalReached: HabitRules.IsGoalReached(streak, h.GoalDays));
            })
            // Порядок строк: по убыванию прогресса, затем по названию.
            .OrderByDescending(r => r.Progress)
            .ThenBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        double average = list.Count == 0
            ? 0
            : Math.Round(rows.Average(r => r.Progress) * 100, 1, MidpointRounding.AwayFromZero);

        return new HabitStatistics(
            TotalHabits: list.Count,
            DoneToday: rows.Count(r => r.IsDoneToday),
            GoalsReached: rows.Count(r => r.IsGoalReached),
            AverageProgressPercent: average,
            LongestCurrentStreak: rows.Count == 0 ? 0 : rows.Max(r => r.EffectiveStreak),
            LongestEverStreak: list.Count == 0 ? 0 : list.Max(h => h.BestStreak),
            Rows: rows);
    }
}