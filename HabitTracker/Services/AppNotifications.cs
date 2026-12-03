using HabitTracker.Logic;

namespace HabitTracker.Services;

// Все тексты уведомлений в одном месте (каталог N01–N16).
public static class AppNotifications
{
    // N01: привычка добавлена
    public static string Added(string name) => $"Привычка «{name}» добавлена";

    // N02: привычка отмечена
    public static string Marked(int streak) => $"Отлично! Серия: {HabitTexts.DaysText(streak)}";

    // N03: повторная отметка за день
    public const string AlreadyDone = "Сегодня эта привычка уже отмечена";

    // N04: цель достигнута
    public static string GoalReached(string name, int goal) =>
        $"Поздравляем! Цель «{name}» — {HabitTexts.DaysText(goal)} подряд — достигнута!";

    // N06: подтверждение удаления
    public static string ConfirmDelete(string name) =>
        $"Удалить привычку «{name}»? Серия и прогресс будут потеряны.";

    // N07: привычка удалена
    public static string Deleted(string name) => $"Привычка «{name}» удалена";

    // N09: не удалось загрузить данные
    public const string LoadFailed = "Не удалось загрузить привычки. Повторите попытку.";

    // N10: не удалось сохранить изменения
    public const string SaveFailed = "Не удалось сохранить изменения. Повторите попытку.";

    // N11: дата устройства раньше последней отметки
    public const string ClockMovedBack =
        "Дата на устройстве раньше последней отметки. Проверьте настройки даты и времени.";

    // N12: привычка с таким названием уже есть
    public const string DuplicateName = "Привычка с таким названием уже есть";

    // N13: выход с несохранённым вводом
    public const string ConfirmLeave = "Отменить ввод? Введённые данные будут потеряны.";

    // N14: список пуст
    public const string EmptyList = "Привычек пока нет. Добавьте первую!";

    // N15: достигнут лимит привычек
    public static readonly string LimitReached =
        $"Достигнут предел: {HabitRules.MaxHabits} привычек. Удалите ненужные, чтобы добавить новые.";

    // N16: привычка не найдена
    public const string NotFound = "Привычка не найдена. Список обновлён.";

    public const string EmptyStats = "Нет данных для статистики. Добавьте первую привычку";
}
