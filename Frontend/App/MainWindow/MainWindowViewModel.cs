using ReactiveUI.SourceGenerators;

namespace Frontend.App.MainWindow;

public partial class MainWindowViewModel : ViewModelBase
{
    [Reactive] public partial ViewModelBase? CurrentPage { get; set; }
}