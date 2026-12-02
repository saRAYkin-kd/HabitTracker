namespace HabitTracker.Logic;

// Тексты и склонения — чистая логика, покрыта тестами
public static class HabitTexts
{
    // 1 день, 2 дня, 5 дней, 11 дней, 21 день, 101 день, 111 дней
    public static string DaysWord(int n)
    {
        int abs = Math.Abs(n);
        int lastTwo = abs % 100;
        int lastOne = abs % 10;

        if (lastTwo >= 11 && lastTwo <= 14)
            return "дней";
        if (lastOne == 1)
            return "день";
        if (lastOne >= 2 && lastOne <= 4)
            return "дня";

        return "дней";
    }

    public static string DaysText(int n) => $"{n} {DaysWord(n)}";

    public static string StreakText(int streak) => $"Серия: {DaysText(streak)}";

    public static string ProgressText(int streak, int goal) => $"{streak} из {goal} дн.";

    public static string SummaryText(int doneToday, int total)
        => $"Сегодня выполнено: {doneToday} из {total}";

    public const string StreakBrokenText = "Серия прервана — начните снова сегодня";
    public const string MarkButtonText = "Отметить сегодня";
    public const string DoneButtonText = "Выполнено сегодня ✓";
}