using ReactiveUI;
using ReactiveUI.Primitives;

namespace Frontend.App;

public abstract class ViewModelBase : ReactiveObject
{
    protected ReactiveCommand<RxVoid, RxVoid> GetAsCommand(Action function, IObservable<bool>? canExecute = null)
    {
        ReactiveCommand<RxVoid, RxVoid> command = ReactiveCommand.Create(function, canExecute);
        
        ConfigureErrorLogging(command);
        
        return command;
    }

    protected ReactiveCommand<RxVoid, RxVoid> GetAsCommand(Func<Task> function, IObservable<bool>? canExecute = null)
    {
        ReactiveCommand<RxVoid, RxVoid> command = ReactiveCommand.CreateFromTask(function, canExecute);
        
        ConfigureErrorLogging(command);
        
        return command;
    }

    private static void ConfigureErrorLogging(ReactiveCommand<RxVoid, RxVoid> command)
    {
        command.ThrownExceptions.Subscribe(Console.WriteLine);
    }
}