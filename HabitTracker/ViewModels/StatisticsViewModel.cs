using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Windows.Input;
using HabitTracker.Logic;
using HabitTracker.Models;
using HabitTracker.Services;

namespace HabitTracker.ViewModels;

// Строка списка статистики с готовыми текстами
public class StatRowModel
{
    public StatRowModel(HabitProgressRow row)
    {
        Name = row.Name;
        Glyph = row.Glyph;
        ColorHex = row.ColorHex;
        Progress = row.Progress;
        IsGoalReached = row.IsGoalReached;
        ProgressText = HabitTexts.ProgressText(row.EffectiveStreak, row.GoalDays);
        PercentText = $"{HabitRules.Percent(row.Progress)} %";
    }

    public string Name { get; }
    public string Glyph { get; }
    public string ColorHex { get; }
    public double Progress { get; }
    public bool IsGoalReached { get; }
    public string ProgressText { get; }
    public string PercentText { get; }
}

public class StatisticsViewModel : BaseViewModel
{
    private readonly IHabitService _service;
    private readonly INavigationService _navigation;

    private bool _isLoading;
    private bool _isRefreshing;
    private string _errorMessage = string.Empty;

    private int _total;
    private string _doneTodayText = "0 из 0";
    private int _goalsReached;
    private string _averageText = string.Empty;
    private string _longestCurrentText = string.Empty;
    private string _longestEverText = string.Empty;

    public StatisticsViewModel(IHabitService service, INavigationService navigation)
    {
        _service = service;
        _navigation = navigation;

        RefreshCommand = new Command(async () => await RunSafeAsync(LoadAsync));
        AddHabitCommand = new Command(async () => await GoAddAsync());
    }

    public ObservableCollection<StatRowModel> Rows { get; } = new();

    public ICommand RefreshCommand { get; }
    public ICommand AddHabitCommand { get; }

    public int Total
    {
        get => _total;
        private set
        {
            if (SetProperty(ref _total, value))
                OnPropertyChanged(nameof(IsEmpty));
        }
    }

    public bool IsEmpty => Total == 0 && !IsLoading && !HasError;

    public string DoneTodayText { get => _doneTodayText; private set => SetProperty(ref _doneTodayText, value); }
    public int GoalsReached { get => _goalsReached; private set => SetProperty(ref _goalsReached, value); }
    public string AverageText { get => _averageText; private set => SetProperty(ref _averageText, value); }
    public string LongestCurrentText { get => _longestCurrentText; private set => SetProperty(ref _longestCurrentText, value); }
    public string LongestEverText { get => _longestEverText; private set => SetProperty(ref _longestEverText, value); }

    public bool IsLoading
    {
        get => _isLoading;
        private set
        {
            if (SetProperty(ref _isLoading, value))
                OnPropertyChanged(nameof(IsEmpty));
        }
    }

    public bool IsRefreshing
    {
        get => _isRefreshing;
        set => SetProperty(ref _isRefreshing, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        private set
        {
            if (SetProperty(ref _errorMessage, value))
            {
                OnPropertyChanged(nameof(HasError));
                OnPropertyChanged(nameof(IsEmpty));
            }
        }
    }

    public bool HasError => ErrorMessage.Length > 0;

    public string EmptyText => AppNotifications.EmptyStats;

    public async Task RefreshAsync() => await RunSafeAsync(LoadAsync);

    private async Task LoadAsync()
    {
        IsLoading = true;
        try
        {
            HabitStatistics stats = await _service.GetStatisticsAsync();

            Total = stats.TotalHabits;
            DoneTodayText = $"{stats.DoneToday} из {stats.TotalHabits}";
            GoalsReached = stats.GoalsReached;
            AverageText = $"Средний прогресс: {stats.AverageProgressPercent.ToString("0.#", CultureInfo.CurrentCulture)} %";
            LongestCurrentText = $"Лучшая текущая серия: {HabitTexts.DaysText(stats.LongestCurrentStreak)}";
            LongestEverText = $"Рекорд за всё время: {HabitTexts.DaysText(stats.LongestEverStreak)}";

            Rows.Clear();
            foreach (var row in stats.Rows)
                Rows.Add(new StatRowModel(row));

            ErrorMessage = string.Empty;
        }
        finally
        {
            IsLoading = false;
            IsRefreshing = false;
        }
    }

    // T8: пустая статистика -> вкладка «Привычки» -> форма добавления
    private async Task GoAddAsync()
    {
        try
        {
            await _navigation.GoToHabitsTabAsync();
            await _navigation.GoToAddHabitAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[VM] Переход: {ex}");
        }
    }

    private async Task RunSafeAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (HabitException ex)
        {
            Debug.WriteLine($"[VM] {ex.Kind}: {ex.Message}");
            ErrorMessage = AppNotifications.LoadFailed;
            IsLoading = false;
            IsRefreshing = false;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[VM] Непредвиденная ошибка: {ex}");
            ErrorMessage = AppNotifications.LoadFailed;
            IsLoading = false;
            IsRefreshing = false;
        }
    }
}