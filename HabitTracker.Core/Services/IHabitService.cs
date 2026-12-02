using HabitTracker.Models;

namespace HabitTracker.Services;

public interface IHabitService
{
    Task<IReadOnlyList<Habit>> GetAllAsync();
    Task<Habit?> GetByIdAsync(int id);
    Task<Habit> AddAsync(NewHabit request);                  // бросает HabitException
    Task<MarkResult> MarkCompletedTodayAsync(int habitId);   // бросает HabitException
    Task DeleteAsync(int habitId);
    Task<HabitStatistics> GetStatisticsAsync();
}