namespace HabitTracker.Services;

// Реальные часы: локальная дата без времени
public class SystemClock : IClock
{
    public DateTime Today => DateTime.Today;
}