namespace HabitTracker.Services;

public class ShellNavigationService : INavigationService
{
    public Task GoToAddHabitAsync() => Shell.Current.GoToAsync("add-habit");

    public Task GoToDetailsAsync(int habitId) => Shell.Current.GoToAsync($"habit-details?id={habitId}");

    // Абсолютный маршрут: переключает вкладку и сбрасывает её стек
    public Task GoToHabitsTabAsync() => Shell.Current.GoToAsync("//habits");

    public Task GoBackAsync() => Shell.Current.GoToAsync("..");
}