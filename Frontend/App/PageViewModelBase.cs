namespace Frontend.App;

public abstract class PageViewModelBase : ViewModelBase
{
    public abstract Task LoadAsync();
}