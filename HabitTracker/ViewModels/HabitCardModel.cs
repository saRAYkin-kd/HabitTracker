using HabitTracker.Logic;
using HabitTracker.Models;

namespace HabitTracker.ViewModels;

// Карточка — вычисленное представление Habit на сегодняшнюю дату.
// После отметки обновляется только одна карточка, а не весь список.
public class HabitCardModel : BaseViewModel
{
    private string _name = string.Empty;
    private string _glyph = string.Empty;
    private string _colorHex = string.Empty;
    private int _effectiveStreak;
    private int _goalDays;
    private double _progress;
    private string _progressText = string.Empty;
    private string _streakText = string.Empty;
    private bool _isDoneToday;
    private bool _isStreakBroken;
    private bool _isGoalReached;
    private bool _isBusy;

    public HabitCardModel(Habit habit, DateTime today)
    {
        Id = habit.Id;
        Update(habit, today);
    }

    public int Id { get; }

    public string Name
    {
        get => _name;
        private set => SetProperty(ref _name, value);
    }

    public string Glyph
    {
        get => _glyph;
        private set => SetProperty(ref _glyph, value);
    }

    public string ColorHex
    {
        get => _colorHex;
        private set => SetProperty(ref _colorHex, value);
    }

    public int EffectiveStreak
    {
        get => _effectiveStreak;
        private set => SetProperty(ref _effectiveStreak, value);
    }

    public int GoalDays
    {
        get => _goalDays;
        private set => SetProperty(ref _goalDays, value);
    }

    public double Progress
    {
        get => _progress;
        private set => SetProperty(ref _progress, value);
    }

    public string ProgressText
    {
        get => _progressText;
        private set => SetProperty(ref _progressText, value);
    }

    public string StreakText
    {
        get => _streakText;
        private set => SetProperty(ref _streakText, value);
    }

    public bool IsDoneToday
    {
        get => _isDoneToday;
        private set
        {
            if (SetProperty(ref _isDoneToday, value))
                OnPropertyChanged(nameof(ButtonText));
        }
    }

    public bool IsStreakBroken
    {
        get => _isStreakBroken;
        private set => SetProperty(ref _isStreakBroken, value);
    }

    public bool IsGoalReached
    {
        get => _isGoalReached;
        private set => SetProperty(ref _isGoalReached, value);
    }

    // Идёт запись: недоступна кнопка этой карточки, а не всех сразу.
    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public string ButtonText => IsDoneToday
        ? HabitTexts.DoneButtonText
        : HabitTexts.MarkButtonText;

    public string StreakBrokenText => HabitTexts.StreakBrokenText;

    public void Update(Habit habit, DateTime today)
    {
        Name = habit.Name;
        Glyph = HabitIcons.GetGlyph(habit.IconKey);
        ColorHex = HabitColors.GetHex(habit.ColorKey);
        GoalDays = habit.GoalDays;

        EffectiveStreak = HabitRules.EffectiveStreak(habit, today);
        Progress = HabitRules.Progress(EffectiveStreak, habit.GoalDays);
        ProgressText = HabitTexts.ProgressText(EffectiveStreak, habit.GoalDays);
        StreakText = HabitTexts.StreakText(EffectiveStreak);
        IsDoneToday = HabitRules.IsDoneToday(habit, today);
        IsStreakBroken = HabitRules.IsStreakBroken(habit, today);
        IsGoalReached = HabitRules.IsGoalReached(EffectiveStreak, habit.GoalDays);
    }
}
