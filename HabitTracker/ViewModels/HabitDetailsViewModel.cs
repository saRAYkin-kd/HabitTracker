using System.Diagnostics;
using System.Windows.Input;
using HabitTracker.Logic;
using HabitTracker.Models;
using HabitTracker.Services;

namespace HabitTracker.ViewModels;

// Функция по варианту: экран деталей привычки
public class HabitDetailsViewModel : BaseViewModel
{
    private readonly IHabitService _service;
    private readonly IClock _clock;
    private readonly IDialogService _dialogs;
    private readonly INavigationService _navigation;

    // Поля именно Command: у ICommand нет ChangeCanExecute()
    private readonly Command _markCommand;
    private readonly Command _deleteCommand;

    private Habit? _habit;
    private bool _isBusy;
    private bool _notFound;
    private string _errorMessage = string.Empty;
    private string _statusMessage = string.Empty;

    private string _name = string.Empty;
    private string _description = string.Empty;
    private string _glyph = string.Empty;
    private string _colorHex = HabitColors.GetHex(HabitColors.Default);
    private string _streakText = string.Empty;
    private string _bestStreakText = string.Empty;
    private string _createdText = string.Empty;
    private string _progressText = string.Empty;
    private double _progress;
    private bool _isDoneToday;
    private bool _isGoalReached;
    private bool _isStreakBroken;

    public HabitDetailsViewModel(IHabitService service, IClock clock,
                                 IDialogService dialogs, INavigationService navigation)
    {
        _service = service;
        _clock = clock;
        _dialogs = dialogs;
        _navigation = navigation;

        _markCommand = new Command(
            execute: async () => await MarkAsync(),
            canExecute: () => !IsBusy && !IsDoneToday && !NotFound);

        _deleteCommand = new Command(
            execute: async () => await DeleteAsync(),
            canExecute: () => !IsBusy && !NotFound);
    }

    public ICommand MarkCommand => _markCommand;
    public ICommand DeleteCommand => _deleteCommand;

    public string Name { get => _name; private set => SetProperty(ref _name, value); }
    public string Description { get => _description; private set => SetProperty(ref _description, value); }
    public string Glyph { get => _glyph; private set => SetProperty(ref _glyph, value); }
    public string ColorHex { get => _colorHex; private set => SetProperty(ref _colorHex, value); }
    public string StreakText { get => _streakText; private set => SetProperty(ref _streakText, value); }
    public string BestStreakText { get => _bestStreakText; private set => SetProperty(ref _bestStreakText, value); }
    public string CreatedText { get => _createdText; private set => SetProperty(ref _createdText, value); }
    public string ProgressText { get => _progressText; private set => SetProperty(ref _progressText, value); }
    public double Progress { get => _progress; private set => SetProperty(ref _progress, value); }
    public bool IsStreakBroken { get => _isStreakBroken; private set => SetProperty(ref _isStreakBroken, value); }
    public bool IsGoalReached { get => _isGoalReached; private set => SetProperty(ref _isGoalReached, value); }

    public bool IsDoneToday
    {
        get => _isDoneToday;
        private set
        {
            if (SetProperty(ref _isDoneToday, value))
            {
                OnPropertyChanged(nameof(MarkButtonText));
                _markCommand.ChangeCanExecute();
            }
        }
    }

    public string MarkButtonText => IsDoneToday ? HabitTexts.DoneButtonText : HabitTexts.MarkButtonText;

    public string StreakBrokenText => HabitTexts.StreakBrokenText;

    public bool NotFound
    {
        get => _notFound;
        private set
        {
            if (SetProperty(ref _notFound, value))
            {
                _markCommand.ChangeCanExecute();
                _deleteCommand.ChangeCanExecute();
            }
        }
    }

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
            {
                _markCommand.ChangeCanExecute();
                _deleteCommand.ChangeCanExecute();
            }
        }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        private set
        {
            if (SetProperty(ref _errorMessage, value))
                OnPropertyChanged(nameof(HasError));
        }
    }

    public bool HasError => ErrorMessage.Length > 0;

    public string StatusMessage
    {
        get => _statusMessage;
        private set
        {
            if (SetProperty(ref _statusMessage, value))
                OnPropertyChanged(nameof(HasStatusMessage));
        }
    }

    public bool HasStatusMessage => StatusMessage.Length > 0;

    // Загрузка по id (сеттер QueryProperty не может быть async)
    public async Task LoadAsync(int id)
    {
        try
        {
            _habit = await _service.GetByIdAsync(id);
            if (_habit is null)
            {
                NotFound = true;
                return;
            }

            NotFound = false;
            Apply(_habit);
            ErrorMessage = string.Empty;
        }
        catch (HabitException ex)
        {
            Debug.WriteLine($"[VM] Детали: {ex.Kind}");
            ErrorMessage = AppNotifications.LoadFailed;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[VM] Непредвиденная ошибка: {ex}");
            ErrorMessage = AppNotifications.LoadFailed;
        }
    }

    private void Apply(Habit habit)
    {
        DateTime today = _clock.Today;
        int streak = HabitRules.EffectiveStreak(habit, today);

        Name = habit.Name;
        Description = string.IsNullOrWhiteSpace(habit.Description) ? "Без описания" : habit.Description;
        Glyph = HabitIcons.GetGlyph(habit.IconKey);
        ColorHex = HabitColors.GetHex(habit.ColorKey);
        StreakText = HabitTexts.StreakText(streak);
        BestStreakText = $"Лучшая серия: {HabitTexts.DaysText(habit.BestStreak)}";
        CreatedText = $"Создана: {habit.CreatedAt:dd.MM.yyyy}";
        ProgressText = HabitTexts.ProgressText(streak, habit.GoalDays);
        Progress = HabitRules.Progress(streak, habit.GoalDays);
        IsDoneToday = HabitRules.IsDoneToday(habit, today);
        IsStreakBroken = HabitRules.IsStreakBroken(habit, today);
        IsGoalReached = HabitRules.IsGoalReached(streak, habit.GoalDays);
    }

    private async Task MarkAsync()
    {
        if (_habit is null || IsBusy)
            return;

        IsBusy = true;
        try
        {
            var result = await _service.MarkCompletedTodayAsync(_habit.Id);
            _habit = result.Habit;
            Apply(_habit);
            ErrorMessage = string.Empty;

            if (result.Outcome == MarkOutcome.GoalReached)
            {
                await _dialogs.AlertAsync("Цель достигнута",
                    AppNotifications.GoalReached(_habit.Name, _habit.GoalDays));
            }
            else if (result.Outcome == MarkOutcome.AlreadyDoneToday)
            {
                StatusMessage = AppNotifications.AlreadyDone;
            }
            else
            {
                StatusMessage = AppNotifications.Marked(HabitRules.EffectiveStreak(_habit, _clock.Today));
            }
        }
        catch (HabitException ex)
        {
            await HandleErrorAsync(ex);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[VM] Отметка: {ex}");
            ErrorMessage = AppNotifications.SaveFailed;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task DeleteAsync()
    {
        if (_habit is null || IsBusy)
            return;

        bool confirmed = await _dialogs.ConfirmAsync("Удаление",
            AppNotifications.ConfirmDelete(_habit.Name), "Удалить", "Отмена");
        if (!confirmed)
            return;

        IsBusy = true;
        try
        {
            await _service.DeleteAsync(_habit.Id);
            await _navigation.GoBackAsync();   // список обновится в OnAppearing
        }
        catch (HabitException ex)
        {
            await HandleErrorAsync(ex);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[VM] Удаление: {ex}");
            ErrorMessage = AppNotifications.SaveFailed;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task HandleErrorAsync(HabitException ex)
    {
        Debug.WriteLine($"[VM] {ex.Kind}: {ex.Message}");
        switch (ex.Kind)
        {
            case HabitErrorKind.ClockMovedBack:
                await _dialogs.AlertAsync("Ошибка даты", AppNotifications.ClockMovedBack);
                break;
            case HabitErrorKind.NotFound:
                NotFound = true;
                StatusMessage = AppNotifications.NotFound;
                break;
            default:
                ErrorMessage = AppNotifications.SaveFailed;
                break;
        }
    }
}