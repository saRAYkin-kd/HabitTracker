namespace HabitTracker.Services;

public class ShellDialogService : IDialogService
{
    private static Page CurrentPage =>
        Shell.Current?.CurrentPage
        ?? Application.Current?.Windows.FirstOrDefault()?.Page
        ?? throw new InvalidOperationException("Нет активной страницы для диалога");

    public Task<bool> ConfirmAsync(string title, string message, string accept, string cancel)
        => CurrentPage.DisplayAlertAsync(title, message, accept, cancel);

    public Task AlertAsync(string title, string message, string close = "OK")
        => CurrentPage.DisplayAlertAsync(title, message, close);
}