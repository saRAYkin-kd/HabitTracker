using HabitTracker.Models;

namespace HabitTracker.Logic;

public static class HabitValidator
{
    public const int MinNameLength = 3;
    public const int MaxNameLength = 50;
    public const int MaxDescriptionLength = 200;

    // "  Пить   воду " -> "Пить воду"
    public static string Normalize(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        var words = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        return string.Join(' ', words);
    }

    // Проверка одного поля названия (inline-подсказка под Entry)
    public static string? ValidateName(string? name)
    {
        string text = Normalize(name);

        if (text.Length == 0)
            return "Введите название привычки";
        if (text.Length < MinNameLength)
            return $"Название должно содержать не менее {MinNameLength} символов";
        if (text.Length > MaxNameLength)
            return $"Название не должно превышать {MaxNameLength} символов";

        return null;
    }

    // Полная проверка запроса: нормализованный запрос или HabitException
    public static NewHabit Validate(NewHabit request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var errors = new Dictionary<string, string>();

        string name = Normalize(request.Name);
        string? nameError = ValidateName(request.Name);
        if (nameError is not null)
            errors[nameof(NewHabit.Name)] = nameError;

        string description = (request.Description ?? string.Empty).Trim();
        if (description.Length > MaxDescriptionLength)
            errors[nameof(NewHabit.Description)] =
                $"Описание не должно превышать {MaxDescriptionLength} символов";

        if (!HabitIcons.All.Any(i => i.Key == request.IconKey))
            errors[nameof(NewHabit.IconKey)] = "Выберите иконку из списка";

        if (!HabitColors.All.Any(c => c.Key == request.ColorKey))
            errors[nameof(NewHabit.ColorKey)] = "Выберите цвет из списка";

        if (!HabitRules.AllowedGoals.Contains(request.GoalDays))
            errors[nameof(NewHabit.GoalDays)] = "Выберите цель из списка";

        if (errors.Count > 0)
            throw new HabitException(HabitErrorKind.ValidationFailed,
                "Проверьте правильность заполнения полей", errors);

        return request with { Name = name, Description = description };
    }
}