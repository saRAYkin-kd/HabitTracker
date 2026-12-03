using HabitTracker.Models;

namespace HabitTracker.Logic;

// Правила серии и прогресса. Чистая логика: никаких MAUI и БД.
public static class HabitRules
{
    public const int MaxHabits = 30;

    public static readonly IReadOnlyList<int> AllowedGoals = new[] { 7, 14, 21, 30, 66, 100 };

    // Отметка «выполнено сегодня». Сценарии S1–S12.
    public static MarkOutcome Mark(Habit habit, DateTime today)
    {
        ArgumentNullException.ThrowIfNull(habit);
        today = today.Date;

        DateTime? last = habit.LastCompletedDate?.Date;

        // R5: дата устройства раньше последней отметки — данные не меняем
        if (last.HasValue && last.Value > today)
            throw new HabitException(HabitErrorKind.ClockMovedBack,
                "Дата на устройстве раньше последней отметки. Проверьте настройки даты и времени.");

        // R2: сегодня уже отмечено
        if (last.HasValue && last.Value == today)
            return MarkOutcome.AlreadyDoneToday;

        // R3: вчера (календарно, а не «24 часа») — серия продолжается
        if (last.HasValue && last.Value == today.AddDays(-1))
            habit.CurrentStreak += 1;
        else
            habit.CurrentStreak = 1;      // R1 (первая отметка) и R4 (серия прервана)

        habit.LastCompletedDate = today;

        // R6: рекорд
        if (habit.CurrentStreak > habit.BestStreak)
            habit.BestStreak = habit.CurrentStreak;

        // R7: цель достигнута ровно в день, когда серия стала равна цели
        return habit.CurrentStreak == habit.GoalDays
            ? MarkOutcome.GoalReached
            : MarkOutcome.Completed;
    }

    // Эффективная серия на сегодня (в базе при пропуске дня не обнуляется)
    public static int EffectiveStreak(Habit habit, DateTime today)
    {
        ArgumentNullException.ThrowIfNull(habit);
        today = today.Date;
        DateTime? last = habit.LastCompletedDate?.Date;

        if (last is null)
            return 0;

        if (last.Value > today)                 // некорректная дата устройства
            return habit.CurrentStreak;

        if (last.Value >= today.AddDays(-1))    // сегодня или вчера
            return habit.CurrentStreak;

        return 0;                               // серия прервана
    }

    public static bool IsStreakBroken(Habit habit, DateTime today)
    {
        ArgumentNullException.ThrowIfNull(habit);
        today = today.Date;
        DateTime? last = habit.LastCompletedDate?.Date;

        return last.HasValue && last.Value < today.AddDays(-1) && habit.CurrentStreak > 0;
    }

    public static bool IsDoneToday(Habit habit, DateTime today)
        => habit.LastCompletedDate?.Date == today.Date;

    // 0.0 … 1.0 для ProgressBar
    public static double Progress(int effectiveStreak, int goalDays)
    {
        if (goalDays <= 0)
            return 0;

        return Math.Min((double)effectiveStreak / goalDays, 1.0);
    }

    public static int Percent(double progress)
        => (int)Math.Round(progress * 100, MidpointRounding.AwayFromZero);

    public static bool IsGoalReached(int effectiveStreak, int goalDays)
        => effectiveStreak >= goalDays;
}