using HabitTracker.Models;
using HabitTracker.Services;
using SQLite;

namespace HabitTracker.Data;

// Доступ к данным (CRUD). Бизнес-правил здесь нет.
public class SqliteHabitRepository : IHabitRepository
{
    private SQLiteAsyncConnection? _database;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    // Ленивая и потокобезопасная инициализация (как TaskDatabase из работы №10)
    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_database is not null)
            return _database;

        await _initLock.WaitAsync();
        try
        {
            if (_database is not null)
                return _database;

            var connection = new SQLiteAsyncConnection(
                DatabaseConstants.DatabasePath, DatabaseConstants.Flags);

            await connection.CreateTableAsync<Habit>();

            _database = connection;   // публикуем только готовое соединение
            return _database;
        }
        finally
        {
            _initLock.Release();
        }
    }

    public async Task<IReadOnlyList<Habit>> GetAllAsync()
    {
        var db = await GetConnectionAsync();
        return await db.Table<Habit>().OrderBy(h => h.Id).ToListAsync();
    }

    public async Task<Habit?> GetByIdAsync(int id)
    {
        var db = await GetConnectionAsync();
        return await db.FindAsync<Habit>(id);
    }

    public async Task<int> InsertAsync(Habit habit)
    {
        var db = await GetConnectionAsync();
        await db.InsertAsync(habit);     // Id назначает база (AutoIncrement)
        return habit.Id;
    }

    public async Task UpdateAsync(Habit habit)
    {
        var db = await GetConnectionAsync();
        int rows = await db.UpdateAsync(habit);
        if (rows == 0)
            throw new InvalidOperationException($"Привычка Id={habit.Id} не найдена в базе");
    }

    public async Task DeleteAsync(int id)
    {
        var db = await GetConnectionAsync();
        await db.DeleteAsync<Habit>(id);
    }
}