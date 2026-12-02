using HabitTracker.Services;

namespace HabitTracker.Tests.Doubles;

// Часы с изменяемой датой: тесты не зависят от текущего дня
public sealed class FakeClock : IClock
{
    public DateTime Today { get; set; } = new DateTime(2027, 3, 10);
}