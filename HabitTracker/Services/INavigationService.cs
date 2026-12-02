namespace HabitTracker.Services;

// Переходы из ViewModel без ссылки на Shell
public interface INavigationService
{
    Task GoToAddHabitAsync();
    Task GoToDetailsAsync(int habitId);
    Task GoToHabitsTabAsync();
    Task GoBackAsync();
}