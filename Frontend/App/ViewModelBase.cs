using ReactiveUI;
using ReactiveUI.Primitives;

namespace Frontend.App;

public abstract class ViewModelBase : ReactiveObject
{
    protected ReactiveCommand<RxVoid, RxVoid> GetAsCommand(Action function)
    {
        ReactiveCommand<RxVoid, RxVoid> command = ReactiveCommand.Create(function);
        
        ConfigureErrorLogging(command);
        
        return command;
    }

    protected ReactiveCommand<RxVoid, RxVoid> GetAsCommand(Func<Task> function)
    {
        ReactiveCommand<RxVoid, RxVoid> command = ReactiveCommand.CreateFromTask(function);
        
        ConfigureErrorLogging(command);
        
        return command;
    }

    private static void ConfigureErrorLogging(ReactiveCommand<RxVoid, RxVoid> command)
    {
        command.ThrownExceptions.Subscribe(Console.WriteLine);
    }
}