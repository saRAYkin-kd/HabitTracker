using HabitTracker.Models;

namespace HabitTracker.Services;

// Только доступ к данным, без бизнес-правил
public interface IHabitRepository
{
    Task<IReadOnlyList<Habit>> GetAllAsync();
    Task<Habit?> GetByIdAsync(int id);
    Task<int> InsertAsync(Habit habit);   // возвращает Id
    Task UpdateAsync(Habit habit);
    Task DeleteAsync(int id);
}