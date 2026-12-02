namespace HabitTracker.Models;

// Запрос на создание привычки
public sealed record NewHabit(
    string Name,
    string Description,
    string IconKey,
    string ColorKey,
    int GoalDays);