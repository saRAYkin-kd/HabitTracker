using HabitTracker.Logic;
using HabitTracker.Models;
using HabitTracker.Services;
using HabitTracker.Tests.Doubles;

namespace HabitTracker.Tests;

// Сервис с двойниками: без SQLite, без сети, без реального времени
public class HabitServiceTests
{
    private static (HabitService service, InMemoryHabitRepository repo, FakeClock clock) Create()
    {
        var repo = new InMemoryHabitRepository();
        var clock = new FakeClock();
        return (new HabitService(repo, clock), repo, clock);
    }

    [Fact]
    public async Task AddAsync_ValidRequest_SavesWithIdAndCreatedAtFromClock()
    {
        var (service, _, clock) = Create();

        var habit = await service.AddAsync(TestData.New(name: "  Пить   воду "));

        Assert.True(habit.Id > 0);
        Assert.Equal("Пить воду", habit.Name);
        Assert.Equal(clock.Today, habit.CreatedAt);
        Assert.Equal(0, habit.CurrentStreak);
        Assert.Null(habit.LastCompletedDate);
        Assert.Single(await service.GetAllAsync());
    }

    [Fact]
    public async Task AddAsync_DuplicateIgnoringCase_ThrowsDuplicateName()
    {
        var (service, _, _) = Create();
        await service.AddAsync(TestData.New(name: "Пить воду"));

        var ex = await Assert.ThrowsAsync<HabitException>(
            () => service.AddAsync(TestData.New(name: "пить ВОДУ")));

        Assert.Equal(HabitErrorKind.DuplicateName, ex.Kind);
    }

    [Fact]
    public async Task AddAsync_InvalidName_ThrowsValidationWithFieldErrors()
    {
        var (service, _, _) = Create();

        var ex = await Assert.ThrowsAsync<HabitException>(() => service.AddAsync(TestData.New(name: "ab")));

        Assert.Equal(HabitErrorKind.ValidationFailed, ex.Kind);
        Assert.True(ex.FieldErrors.ContainsKey(nameof(NewHabit.Name)));
    }

    [Fact]
    public async Task AddAsync_31stHabit_ThrowsLimitReached()
    {
        var (service, _, _) = Create();
        for (int i = 1; i <= HabitRules.MaxHabits; i++)
            await service.AddAsync(TestData.New(name: $"Привычка номер {i}"));

        var ex = await Assert.ThrowsAsync<HabitException>(
            () => service.AddAsync(TestData.New(name: "Ещё одна привычка")));

        Assert.Equal(HabitErrorKind.LimitReached, ex.Kind);
        Assert.Equal(30, (await service.GetAllAsync()).Count);
    }

    [Fact]
    public async Task Mark_FirstTime_CompletedStreakOne()
    {
        var (service, _, _) = Create();
        var habit = await service.AddAsync(TestData.New());

        var result = await service.MarkCompletedTodayAsync(habit.Id);

        Assert.Equal(MarkOutcome.Completed, result.Outcome);
        Assert.Equal(1, result.Habit.CurrentStreak);

        var saved = await service.GetByIdAsync(habit.Id);
        Assert.Equal(1, saved!.CurrentStreak);
    }

    [Fact]
    public async Task Mark_TwiceSameDay_AlreadyDoneToday()
    {
        var (service, _, _) = Create();
        var habit = await service.AddAsync(TestData.New());

        await service.MarkCompletedTodayAsync(habit.Id);
        var second = await service.MarkCompletedTodayAsync(habit.Id);

        Assert.Equal(MarkOutcome.AlreadyDoneToday, second.Outcome);
        Assert.Equal(1, second.Habit.CurrentStreak);
    }

    [Fact]
    public async Task Mark_NextDay_StreakGrows()
    {
        var (service, _, clock) = Create();
        var habit = await service.AddAsync(TestData.New());

        await service.MarkCompletedTodayAsync(habit.Id);
        clock.Today = clock.Today.AddDays(1);
        var result = await service.MarkCompletedTodayAsync(habit.Id);

        Assert.Equal(MarkOutcome.Completed, result.Outcome);
        Assert.Equal(2, result.Habit.CurrentStreak);
    }

    [Fact]
    public async Task Mark_GoalDay_ReturnsGoalReachedOnce()
    {
        var (service, repo, clock) = Create();
        var habit = await service.AddAsync(TestData.New(goal: 7));
        habit.CurrentStreak = 6;
        habit.BestStreak = 6;
        habit.LastCompletedDate = clock.Today.AddDays(-1);
        await repo.UpdateAsync(habit);

        var reached = await service.MarkCompletedTodayAsync(habit.Id);
        Assert.Equal(MarkOutcome.GoalReached, reached.Outcome);

        clock.Today = clock.Today.AddDays(1);
        var next = await service.MarkCompletedTodayAsync(habit.Id);
        Assert.Equal(MarkOutcome.Completed, next.Outcome);
    }

    [Fact]
    public async Task Mark_ClockMovedBack_ThrowsAndDataUnchanged()
    {
        var (service, _, clock) = Create();
        var habit = await service.AddAsync(TestData.New());
        await service.MarkCompletedTodayAsync(habit.Id);

        clock.Today = clock.Today.AddDays(-1);

        var ex = await Assert.ThrowsAsync<HabitException>(
            () => service.MarkCompletedTodayAsync(habit.Id));

        Assert.Equal(HabitErrorKind.ClockMovedBack, ex.Kind);
        var saved = await service.GetByIdAsync(habit.Id);
        Assert.Equal(1, saved!.CurrentStreak);
    }

    [Fact]
    public async Task Mark_MissingHabit_ThrowsNotFound()
    {
        var (service, _, _) = Create();

        var ex = await Assert.ThrowsAsync<HabitException>(() => service.MarkCompletedTodayAsync(999));

        Assert.Equal(HabitErrorKind.NotFound, ex.Kind);
    }

    [Fact]
    public async Task DeleteAsync_RemovesHabit()
    {
        var (service, _, _) = Create();
        var habit = await service.AddAsync(TestData.New());

        await service.DeleteAsync(habit.Id);

        Assert.Empty(await service.GetAllAsync());
    }

    [Fact]
    public async Task DeleteAsync_MissingHabit_ThrowsNotFound()
    {
        var (service, _, _) = Create();

        var ex = await Assert.ThrowsAsync<HabitException>(() => service.DeleteAsync(999));

        Assert.Equal(HabitErrorKind.NotFound, ex.Kind);
    }

    [Fact]
    public async Task GetAllAsync_StorageFailure_ThrowsStorageKind()
    {
        var service = new HabitService(new BrokenHabitRepository(), new FakeClock());

        var ex = await Assert.ThrowsAsync<HabitException>(() => service.GetAllAsync());

        Assert.Equal(HabitErrorKind.Storage, ex.Kind);
        Assert.NotNull(ex.InnerException);
    }

    [Fact]
    public async Task AddAsync_StorageFailure_ThrowsStorageKind()
    {
        var service = new HabitService(new BrokenHabitRepository(), new FakeClock());

        var ex = await Assert.ThrowsAsync<HabitException>(() => service.AddAsync(TestData.New()));

        Assert.Equal(HabitErrorKind.Storage, ex.Kind);
    }

    [Fact]
    public async Task GetStatisticsAsync_ReturnsCalculatedStatistics()
    {
        var (service, _, _) = Create();
        var habit = await service.AddAsync(TestData.New());
        await service.MarkCompletedTodayAsync(habit.Id);

        var stats = await service.GetStatisticsAsync();

        Assert.Equal(1, stats.TotalHabits);
        Assert.Equal(1, stats.DoneToday);
        Assert.Single(stats.Rows);
    }
}