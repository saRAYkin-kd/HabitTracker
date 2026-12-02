namespace HabitTracker.Services;

// Диалоги из ViewModel (сама ViewModel про DisplayAlert не знает)
public interface IDialogService
{
    Task<bool> ConfirmAsync(string title, string message, string accept, string cancel);
    Task AlertAsync(string title, string message, string close = "OK");
}