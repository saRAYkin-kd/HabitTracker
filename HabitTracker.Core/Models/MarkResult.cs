namespace HabitTracker.Models;

public enum MarkOutcome
{
    Completed,          // серия увеличена
    GoalReached,        // серия увеличена и впервые достигла цели
    AlreadyDoneToday    // сегодня уже отмечено
}

public sealed record MarkResult(MarkOutcome Outcome, Habit Habit);