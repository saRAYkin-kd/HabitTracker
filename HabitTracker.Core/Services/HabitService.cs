using HabitTracker.Logic;
using HabitTracker.Models;

namespace HabitTracker.Services;

// Бизнес-правила: валидация, лимиты, отметка, статистика. Про платформу не знает.
public class HabitService : IHabitService
{
    private readonly IHabitRepository _repository;
    private readonly IClock _clock;

    public HabitService(IHabitRepository repository, IClock clock)
    {
        _repository = repository;
        _clock = clock;
    }

    public async Task<IReadOnlyList<Habit>> GetAllAsync()
    {
        try
        {
            return await _repository.GetAllAsync();
        }
        catch (Exception ex)
        {
            throw new HabitException(HabitErrorKind.Storage,
                "Не удалось загрузить привычки. Повторите попытку.", inner: ex);
        }
    }

    public async Task<Habit?> GetByIdAsync(int id)
    {
        try
        {
            return await _repository.GetByIdAsync(id);
        }
        catch (Exception ex)
        {
            throw new HabitException(HabitErrorKind.Storage,
                "Не удалось загрузить привычку. Повторите попытку.", inner: ex);
        }
    }

    public async Task<Habit> AddAsync(NewHabit request)
    {
        // 1. Валидация полей
        NewHabit clean = HabitValidator.Validate(request);

        IReadOnlyList<Habit> all;
        try
        {
            all = await _repository.GetAllAsync();
        }
        catch (Exception ex)
        {
            throw new HabitException(HabitErrorKind.Storage,
                "Не удалось сохранить изменения. Повторите попытку.", inner: ex);
        }

        // 2. Лимит количества
        if (all.Count >= HabitRules.MaxHabits)
            throw new HabitException(HabitErrorKind.LimitReached,
                $"Достигнут предел: {HabitRules.MaxHabits} привычек. Удалите ненужные, чтобы добавить новые.");

        // 3. Уникальность названия без учёта регистра
        if (all.Any(h => string.Equals(h.Name?.Trim(), clean.Name, StringComparison.OrdinalIgnoreCase)))
            throw new HabitException(HabitErrorKind.DuplicateName,
                "Привычка с таким названием уже есть");

        var habit = new Habit
        {
            Name = clean.Name,
            Description = clean.Description,
            IconKey = clean.IconKey,
            ColorKey = clean.ColorKey,
            GoalDays = clean.GoalDays,
            CurrentStreak = 0,
            BestStreak = 0,
            LastCompletedDate = null,
            CreatedAt = _clock.Today          // дата из IClock, а не DateTime.Now
        };

        try
        {
            habit.Id = await _repository.InsertAsync(habit);
        }
        catch (Exception ex)
        {
            throw new HabitException(HabitErrorKind.Storage,
                "Не удалось сохранить изменения. Повторите попытку.", inner: ex);
        }

        return habit;
    }

    public async Task<MarkResult> MarkCompletedTodayAsync(int habitId)
    {
        Habit habit = await GetExistingAsync(habitId);

        // ClockMovedBack — в базу ничего не пишем
        MarkOutcome outcome = HabitRules.Mark(habit, _clock.Today);

        if (outcome == MarkOutcome.AlreadyDoneToday)
            return new MarkResult(outcome, habit);

        try
        {
            await _repository.UpdateAsync(habit);
        }
        catch (Exception ex)
        {
            throw new HabitException(HabitErrorKind.Storage,
                "Не удалось сохранить изменения. Повторите попытку.", inner: ex);
        }

        return new MarkResult(outcome, habit);
    }

    public async Task DeleteAsync(int habitId)
    {
        await GetExistingAsync(habitId);

        try
        {
            await _repository.DeleteAsync(habitId);
        }
        catch (Exception ex)
        {
            throw new HabitException(HabitErrorKind.Storage,
                "Не удалось сохранить изменения. Повторите попытку.", inner: ex);
        }
    }

    public async Task<HabitStatistics> GetStatisticsAsync()
    {
        var all = await GetAllAsync();
        return HabitStatisticsCalculator.Calculate(all, _clock.Today);
    }

    private async Task<Habit> GetExistingAsync(int habitId)
    {
        Habit? habit;
        try
        {
            habit = await _repository.GetByIdAsync(habitId);
        }
        catch (Exception ex)
        {
            throw new HabitException(HabitErrorKind.Storage,
                "Не удалось сохранить изменения. Повторите попытку.", inner: ex);
        }

        if (habit is null)
            throw new HabitException(HabitErrorKind.NotFound,
                "Привычка не найдена. Список обновлён.");

        return habit;
    }
}