using ReactiveUI;
using ReactiveUI.Primitives;
using ReactiveUI.Primitives.Concurrency;

namespace Frontend.App;

public abstract class ViewModelBase : ReactiveObject
{
    protected static UiCommand GetAsCommand(Action function, IObservable<bool>? canExecute = null)
    {
        UiCommand command = ReactiveCommand.Create(function, canExecute);

        ConfigureErrorLogging(command);

        return command;
    }

    protected static UiCommand GetAsCommand(Func<Task> function, IObservable<bool>? canExecute = null)
    {
        UiCommand command = ReactiveCommand.CreateFromTask(function, canExecute);

        ConfigureErrorLogging(command);

        return command;
    }

    private static void ConfigureErrorLogging(UiCommand command)
    {
        command.ThrownExceptions.Subscribe(Console.WriteLine);
    }
}