using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using HabitTracker.Logic;
using HabitTracker.Models;
using HabitTracker.Services;

namespace HabitTracker.ViewModels;

public class HabitsViewModel : BaseViewModel
{
    private readonly IHabitService _service;
    private readonly IClock _clock;
    private readonly IDialogService _dialogs;
    private readonly INavigationService _navigation;

    private readonly Command _addCommand;
    private readonly Command<HabitCardModel> _markCommand;
    private readonly Command<HabitCardModel> _deleteCommand;
    private readonly Command<HabitCardModel> _openDetailsCommand;

    private bool _isLoading;
    private bool _isRefreshing;
    private bool _isNavigating;
    private int _loadVersion;
    private string _errorMessage = string.Empty;
    private string _statusMessage = string.Empty;
    private string _summaryText = string.Empty;
    private CancellationTokenSource? _statusCts;

    public HabitsViewModel(IHabitService service, IClock clock,
                           IDialogService dialogs, INavigationService navigation)
    {
        _service = service;
        _clock = clock;
        _dialogs = dialogs;
        _navigation = navigation;

        _addCommand = new Command(
            execute: async () => await OpenAddAsync(),
            canExecute: () => !IsNavigating);

        _markCommand = new Command<HabitCardModel>(
            execute: async card => await MarkAsync(card),
            canExecute: card => card is not null && !card.IsDoneToday && !card.IsBusy);

        _deleteCommand = new Command<HabitCardModel>(
            execute: async card => await DeleteAsync(card),
            canExecute: card => card is not null && !card.IsBusy);

        _openDetailsCommand = new Command<HabitCardModel>(
            execute: async card => await OpenDetailsAsync(card),
            canExecute: _ => !IsNavigating);

        RefreshCommand = new Command(async () => await RunSafeAsync(LoadAsync));
    }

    public ObservableCollection<HabitCardModel> Habits { get; } = new();

    public ICommand AddCommand => _addCommand;
    public ICommand MarkCommand => _markCommand;
    public ICommand DeleteCommand => _deleteCommand;
    public ICommand OpenDetailsCommand => _openDetailsCommand;
    public ICommand RefreshCommand { get; }

    public bool IsLoading
    {
        get => _isLoading;
        private set => SetProperty(ref _isLoading, value);
    }

    public bool IsRefreshing
    {
        get => _isRefreshing;
        set => SetProperty(ref _isRefreshing, value);
    }

    private bool IsNavigating
    {
        get => _isNavigating;
        set
        {
            if (!SetProperty(ref _isNavigating, value))
                return;
            _addCommand.ChangeCanExecute();
            _openDetailsCommand.ChangeCanExecute();
        }
    }

    // Баннер ошибки (N09/N10)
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

    // Строка состояния: скрывается через ~3 секунды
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

    public string SummaryText
    {
        get => _summaryText;
        private set => SetProperty(ref _summaryText, value);
    }

    public string EmptyText => AppNotifications.EmptyList;

    // Вызывается страницей при каждом показе вкладки
    public async Task RefreshAsync() => await RunSafeAsync(LoadAsync);

    // N01: вызывается формой после успешного сохранения
    public void NotifyAdded(string name) => ShowStatus(AppNotifications.Added(name));

    // Возврат из фона / после полуночи
    public void RefreshToday() => _ = RunSafeAsync(LoadAsync);

    private async Task LoadAsync()
    {
        // Защита от устаревших результатов при быстрых повторных загрузках
        int version = ++_loadVersion;

        IsLoading = true;
        try
        {
            var items = await _service.GetAllAsync();

            if (version != _loadVersion)
                return;

            var sorted = HabitSorter.Sort(items, _clock.Today);

            Habits.Clear();
            foreach (var habit in sorted)
                Habits.Add(new HabitCardModel(habit, _clock.Today));

            ErrorMessage = string.Empty;
            UpdateSummary();
        }
        finally
        {
            if (version == _loadVersion)
            {
                IsLoading = false;
                IsRefreshing = false;
            }
        }
    }

    private void UpdateSummary()
    {
        int done = Habits.Count(c => c.IsDoneToday);
        SummaryText = Habits.Count == 0
            ? string.Empty
            : HabitTexts.SummaryText(done, Habits.Count);
    }

    // Пересортировка без полной перезагрузки (карточки те же объекты)
    private void Resort()
    {
        var ordered = Habits
            .OrderBy(c => c.IsDoneToday)
            .ThenByDescending(c => c.EffectiveStreak)
            .ThenBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        for (int i = 0; i < ordered.Count; i++)
        {
            int current = Habits.IndexOf(ordered[i]);
            if (current != i)
                Habits.Move(current, i);
        }
    }

    private async Task MarkAsync(HabitCardModel? card)
    {
        if (card is null || card.IsBusy || card.IsDoneToday)
            return;

        card.IsBusy = true;
        _markCommand.ChangeCanExecute();
        try
        {
            var result = await _service.MarkCompletedTodayAsync(card.Id);

            // Обновляем только эту карточку
            card.Update(result.Habit, _clock.Today);
            Resort();
            UpdateSummary();
            ErrorMessage = string.Empty;

            switch (result.Outcome)
            {
                case MarkOutcome.GoalReached:
                    ShowStatus(AppNotifications.Marked(card.EffectiveStreak));
                    // N04: диалог после обновления карточки
                    await _dialogs.AlertAsync("Цель достигнута",
                        AppNotifications.GoalReached(card.Name, card.GoalDays));
                    break;

                case MarkOutcome.AlreadyDoneToday:
                    ShowStatus(AppNotifications.AlreadyDone);
                    break;

                default:
                    ShowStatus(AppNotifications.Marked(card.EffectiveStreak));
                    break;
            }
        }
        catch (HabitException ex)
        {
            await HandleHabitErrorAsync(ex);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[VM] Отметка: {ex}");
            ErrorMessage = AppNotifications.SaveFailed;
        }
        finally
        {
            card.IsBusy = false;
            _markCommand.ChangeCanExecute();
        }
    }

    private async Task DeleteAsync(HabitCardModel? card)
    {
        if (card is null || card.IsBusy)
            return;

        // N06: подтверждение
        bool confirmed = await _dialogs.ConfirmAsync("Удаление",
            AppNotifications.ConfirmDelete(card.Name), "Удалить", "Отмена");
        if (!confirmed)
            return;

        card.IsBusy = true;
        _deleteCommand.ChangeCanExecute();
        try
        {
            await _service.DeleteAsync(card.Id);
            Habits.Remove(card);
            UpdateSummary();
            ErrorMessage = string.Empty;
            ShowStatus(AppNotifications.Deleted(card.Name));   // N07
        }
        catch (HabitException ex)
        {
            await HandleHabitErrorAsync(ex);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[VM] Удаление: {ex}");
            ErrorMessage = AppNotifications.SaveFailed;
        }
        finally
        {
            card.IsBusy = false;
            _deleteCommand.ChangeCanExecute();
        }
    }

    private async Task OpenAddAsync()
    {
        if (IsNavigating)
            return;

        IsNavigating = true;
        try
        {
            await _navigation.GoToAddHabitAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[VM] Переход: {ex}");
        }
        finally
        {
            IsNavigating = false;
        }
    }

    private async Task OpenDetailsAsync(HabitCardModel? card)
    {
        if (card is null || IsNavigating)
            return;

        IsNavigating = true;
        try
        {
            await _navigation.GoToDetailsAsync(card.Id);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[VM] Переход: {ex}");
        }
        finally
        {
            IsNavigating = false;
        }
    }

    // Kind -> канал уведомления (матрица 10.2)
    private async Task HandleHabitErrorAsync(HabitException ex)
    {
        Debug.WriteLine($"[VM] {ex.Kind}: {ex.Message}");
        switch (ex.Kind)
        {
            case HabitErrorKind.ClockMovedBack:
                await _dialogs.AlertAsync("Ошибка даты", AppNotifications.ClockMovedBack);
                break;

            case HabitErrorKind.NotFound:
                ShowStatus(AppNotifications.NotFound);
                await LoadAsync();
                break;

            case HabitErrorKind.LimitReached:
                await _dialogs.AlertAsync("Предел привычек", AppNotifications.LimitReached);
                break;

            default:
                ErrorMessage = AppNotifications.SaveFailed;
                break;
        }
    }

    // Новое сообщение заменяет прежнее, таймер сбрасывается
    private void ShowStatus(string message)
    {
        _statusCts?.Cancel();
        _statusCts = new CancellationTokenSource();
        var token = _statusCts.Token;

        StatusMessage = message;

        _ = HideStatusLaterAsync(token);
    }

    private async Task HideStatusLaterAsync(CancellationToken token)
    {
        try
        {
            await Task.Delay(3000, token);
            StatusMessage = string.Empty;
        }
        catch (OperationCanceledException)
        {
            // сообщение заменено новым — это нормально
        }
    }

    // «Страховочный» catch: приложение не падает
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