using System.Reflection;
using System.Windows.Input;

namespace HabitTracker.Behaviors;

// Событие элемента (Entry.Unfocused) -> команда ViewModel, без code-behind
public class EventToCommandBehavior : BehaviorBase<View>
{
    public static readonly BindableProperty EventNameProperty =
        BindableProperty.Create(nameof(EventName), typeof(string), typeof(EventToCommandBehavior));

    public static readonly BindableProperty CommandProperty =
        BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(EventToCommandBehavior));

    public string? EventName
    {
        get => (string?)GetValue(EventNameProperty);
        set => SetValue(EventNameProperty, value);
    }

    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    private Delegate? _handler;
    private EventInfo? _eventInfo;

    protected override void OnAttachedTo(View bindable)
    {
        base.OnAttachedTo(bindable);
        if (string.IsNullOrEmpty(EventName))
            return;

        _eventInfo = bindable.GetType().GetRuntimeEvent(EventName);
        if (_eventInfo is null)
            return;

        var method = GetType().GetMethod(nameof(OnEvent), BindingFlags.NonPublic | BindingFlags.Instance)!;
        _handler = method.CreateDelegate(_eventInfo.EventHandlerType!, this);
        _eventInfo.AddEventHandler(bindable, _handler);
    }

    protected override void OnDetachingFrom(View bindable)
    {
        if (_eventInfo is not null && _handler is not null)
            _eventInfo.RemoveEventHandler(bindable, _handler);

        base.OnDetachingFrom(bindable);
    }

    private void OnEvent(object? sender, EventArgs e)
    {
        if (Command?.CanExecute(null) == true)
            Command.Execute(null);
    }
}