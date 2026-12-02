using HabitTracker.Models;
using HabitTracker.Services;

namespace HabitTracker.Tests.Doubles;

// Репозиторий в памяти вместо SQLite
public class InMemoryHabitRepository : IHabitRepository
{
    private readonly List<Habit> _habits = new();
    private int _nextId = 1;

    public Task<IReadOnlyList<Habit>> GetAllAsync()
        => Task.FromResult<IReadOnlyList<Habit>>(_habits.Select(Clone).ToList());

    public Task<Habit?> GetByIdAsync(int id)
    {
        var habit = _habits.FirstOrDefault(h => h.Id == id);
        return Task.FromResult(habit is null ? null : Clone(habit));
    }

    public Task<int> InsertAsync(Habit habit)
    {
        habit.Id = _nextId++;
        _habits.Add(Clone(habit));
        return Task.FromResult(habit.Id);
    }

    public Task UpdateAsync(Habit habit)
    {
        int index = _habits.FindIndex(h => h.Id == habit.Id);
        if (index >= 0)
            _habits[index] = Clone(habit);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        _habits.RemoveAll(h => h.Id == id);
        return Task.CompletedTask;
    }

    // Как настоящая база: при каждом чтении новые объекты
    private static Habit Clone(Habit h) => new()
    {
        Id = h.Id,
        Name = h.Name,
        Description = h.Description,
        IconKey = h.IconKey,
        ColorKey = h.ColorKey,
        GoalDays = h.GoalDays,
        CurrentStreak = h.CurrentStreak,
        BestStreak = h.BestStreak,
        LastCompletedDate = h.LastCompletedDate,
        CreatedAt = h.CreatedAt
    };
}

// Всегда падает — для проверки ошибок хранилища
public sealed class BrokenHabitRepository : IHabitRepository
{
    public Task<IReadOnlyList<Habit>> GetAllAsync() => throw new IOException("диск недоступен");
    public Task<Habit?> GetByIdAsync(int id) => throw new IOException("диск недоступен");
    public Task<int> InsertAsync(Habit habit) => throw new IOException("диск недоступен");
    public Task UpdateAsync(Habit habit) => throw new IOException("диск недоступен");
    public Task DeleteAsync(int id) => throw new IOException("диск недоступен");
}