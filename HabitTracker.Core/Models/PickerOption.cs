namespace HabitTracker.Models;

// Элемент для Picker: ключ хранится в базе, Title показывается пользователю
public sealed record PickerOption(string Key, string Title);