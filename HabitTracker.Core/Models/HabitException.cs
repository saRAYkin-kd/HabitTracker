namespace HabitTracker.Models;

public enum HabitErrorKind
{
    ValidationFailed,
    DuplicateName,
    LimitReached,
    NotFound,
    ClockMovedBack,
    Storage
}

// Ожидаемая (бизнес) ошибка. Message готов для показа пользователю.
public class HabitException : Exception
{
    public HabitErrorKind Kind { get; }

    // Для ValidationFailed: имя поля -> сообщение
    public IReadOnlyDictionary<string, string> FieldErrors { get; }

    public HabitException(HabitErrorKind kind, string message,
        IReadOnlyDictionary<string, string>? fieldErrors = null,
        Exception? inner = null)
        : base(message, inner)
    {
        Kind = kind;
        FieldErrors = fieldErrors ?? new Dictionary<string, string>();
    }
}