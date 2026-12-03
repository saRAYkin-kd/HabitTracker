namespace HabitTracker.Services;

// Сегодняшняя локальная дата без времени. Подменяется в тестах (FakeClock).
public interface IClock
{
    DateTime Today { get; }
}