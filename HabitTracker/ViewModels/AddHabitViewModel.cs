using System.Diagnostics;
using System.Windows.Input;
using HabitTracker.Logic;
using HabitTracker.Models;
using HabitTracker.Services;

namespace HabitTracker.ViewModels;

public class AddHabitViewModel : BaseViewModel
{
    private readonly IHabitService _service;
    private readonly IDialogService _dialogs;
    private readonly INavigationService _navigation;
    private readonly HabitsViewModel _habits;

    private readonly Command _saveCommand;

    private string _name = string.Empty;
    private string _description = string.Empty;
    private PickerOption? _selectedIcon;
    private PickerOption? _selectedColor;
    private PickerOption? _selectedGoal;
    private bool _isBusy;
    private bool _nameTouched;              // была ли потеря фокуса / попытка сохранить
    private string _nameError = string.Empty;
    private string _descriptionError = string.Empty;
    private string _errorMessage = string.Empty;

    public AddHabitViewModel(IHabitService service, IDialogService dialogs,
                             INavigationService navigation, HabitsViewModel habits)
    {
        _service = service;
        _dialogs = dialogs;
        _navigation = navigation;
        _habits = habits;

        IconOptions = HabitIcons.Options();
        ColorOptions = HabitColors.Options();
        GoalOptions = HabitRules.AllowedGoals
            .Select(g => new PickerOption(g.ToString(), HabitTexts.DaysText(g)))
            .ToList();

        // По умолчанию: «Чтение», «Синий», 21 день
        _selectedIcon = IconOptions.First(o => o.Key == HabitIcons.Default);
        _selectedColor = ColorOptions.First(o => o.Key == HabitColors.Default);
        _selectedGoal = GoalOptions.First(o => o.Key == "21");

        _saveCommand = new Command(
            execute: async () => await SaveAsync(),
            canExecute: () => !IsBusy);

        CancelCommand = new Command(async () => await CancelAsync());
        NameUnfocusedCommand = new Command(() =>
        {
            _nameTouched = true;
            ValidateNameField();
        });
    }

    public IReadOnlyList<PickerOption> IconOptions { get; }
    public IReadOnlyList<PickerOption> ColorOptions { get; }
    public IReadOnlyList<PickerOption> GoalOptions { get; }

    public string Name
    {
        get => _name;
        set
        {
            if (!SetProperty(ref _name, value ?? string.Empty))
                return;

            OnPropertyChanged(nameof(NameCounter));
            OnPropertyChanged(nameof(PreviewName));
            // ошибка исчезает, как только исправлена
            if (_nameTouched)
                ValidateNameField();
        }
    }

    public string Description
    {
        get => _description;
        set
        {
            if (!SetProperty(ref _description, value ?? string.Empty))
                return;

            OnPropertyChanged(nameof(DescriptionCounter));
            DescriptionError = Description.Length > HabitValidator.MaxDescriptionLength
                ? $"Описание не должно превышать {HabitValidator.MaxDescriptionLength} символов"
                : string.Empty;
        }
    }

    public PickerOption? SelectedIcon
    {
        get => _selectedIcon;
        set
        {
            if (SetProperty(ref _selectedIcon, value))
                OnPropertyChanged(nameof(PreviewGlyph));
        }
    }

    public PickerOption? SelectedColor
    {
        get => _selectedColor;
        set
        {
            if (SetProperty(ref _selectedColor, value))
                OnPropertyChanged(nameof(PreviewColorHex));
        }
    }

    public PickerOption? SelectedGoal
    {
        get => _selectedGoal;
        set
        {
            if (SetProperty(ref _selectedGoal, value))
                OnPropertyChanged(nameof(PreviewProgressText));
        }
    }

    public string NameCounter => $"Введено {Name.Length} из {HabitValidator.MaxNameLength}";
    public string DescriptionCounter => $"Введено {Description.Length} из {HabitValidator.MaxDescriptionLength}";

    public string PreviewName => string.IsNullOrWhiteSpace(Name) ? "Название привычки" : Name.Trim();
    public string PreviewGlyph => HabitIcons.GetGlyph(SelectedIcon?.Key);
    public string PreviewColorHex => HabitColors.GetHex(SelectedColor?.Key);
    public string PreviewStreakText => HabitTexts.StreakText(0);
    public string PreviewProgressText => HabitTexts.ProgressText(0, GoalValue);

    private int GoalValue => int.TryParse(SelectedGoal?.Key, out int g) ? g : 21;

    public string NameError
    {
        get => _nameError;
        private set
        {
            if (SetProperty(ref _nameError, value))
                OnPropertyChanged(nameof(HasNameError));
        }
    }

    public bool HasNameError => NameError.Length > 0;

    public string DescriptionError
    {
        get => _descriptionError;
        private set
        {
            if (SetProperty(ref _descriptionError, value))
                OnPropertyChanged(nameof(HasDescriptionError));
        }
    }

    public bool HasDescriptionError => DescriptionError.Length > 0;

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

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
                _saveCommand.ChangeCanExecute();
        }
    }

    // Есть ли несохранённый ввод (N13)
    public bool HasUnsavedInput =>
        !string.IsNullOrWhiteSpace(Name) || !string.IsNullOrWhiteSpace(Description);

    // Разрешение уйти после подтверждения (ставит AppShell или SaveAsync)
    public bool AllowLeave { get; set; }

    public ICommand SaveCommand => _saveCommand;
    public ICommand CancelCommand { get; }
    public ICommand NameUnfocusedCommand { get; }

    private void ValidateNameField()
    {
        NameError = HabitValidator.ValidateName(Name) ?? string.Empty;
    }

    private async Task SaveAsync()
    {
        if (IsBusy)
            return;

        _nameTouched = true;
        ValidateNameField();
        if (HasNameError || HasDescriptionError)
            return;

        IsBusy = true;
        ErrorMessage = string.Empty;
        try
        {
            var request = new NewHabit(
                Name,
                Description,
                SelectedIcon?.Key ?? HabitIcons.Default,
                SelectedColor?.Key ?? HabitColors.Default,
                GoalValue);

            var created = await _service.AddAsync(request);

            _habits.NotifyAdded(created.Name);   // N01: строка состояния на главной
            AllowLeave = true;
            await _navigation.GoBackAsync();     // список перезагрузится в OnAppearing
        }
        catch (HabitException ex)
        {
            Debug.WriteLine($"[VM] Сохранение: {ex.Kind}");
            switch (ex.Kind)
            {
                case HabitErrorKind.ValidationFailed:
                    if (ex.FieldErrors.TryGetValue(nameof(NewHabit.Name), out var nameMsg))
                        NameError = nameMsg;
                    if (ex.FieldErrors.TryGetValue(nameof(NewHabit.Description), out var descMsg))
                        DescriptionError = descMsg;
                    break;

                case HabitErrorKind.DuplicateName:
                    NameError = AppNotifications.DuplicateName;   // N12 под полем
                    break;

                case HabitErrorKind.LimitReached:
                    await _dialogs.AlertAsync("Предел привычек", AppNotifications.LimitReached);  // N15
                    break;

                default:
                    ErrorMessage = AppNotifications.SaveFailed;   // N10, ввод сохраняется
                    break;
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[VM] Непредвиденная ошибка: {ex}");
            ErrorMessage = AppNotifications.SaveFailed;
        }
        finally
        {
            IsBusy = false;   // кнопка снова доступна при любом исходе
        }
    }

    private async Task CancelAsync()
    {
        try
        {
            if (!await ConfirmLeaveAsync())
                return;

            AllowLeave = true;
            await _navigation.GoBackAsync();
        }
        catch (Exception ex)
        {
            // Ошибка диалога или навигации не должна ронять приложение.
            Debug.WriteLine($"[VM] Отмена ввода: {ex}");
            ErrorMessage = AppNotifications.SaveFailed;
        }
    }

    // N13: подтверждение выхода с несохранённым вводом
    public async Task<bool> ConfirmLeaveAsync()
    {
        if (AllowLeave || !HasUnsavedInput)
            return true;

        return await _dialogs.ConfirmAsync("Отмена",
            AppNotifications.ConfirmLeave, "Отменить ввод", "Продолжить");
    }
}