using Avalonia.Controls;
using Avalonia.Controls.Templates;
using Frontend.App;

namespace Frontend;

public class ViewLocator : IDataTemplate
{
    public Control? Build(object? param)
    {
        if (param is not ViewModelBase viewModel)
            return null;

        Type viewModelType = viewModel.GetType();
        string viewModelTypeName = viewModelType.FullName
                                   ?? throw new InvalidOperationException(
                                       "ViewModel has no fully qualified type name."
                                   );

        string viewName = viewModelTypeName.Replace("ViewModel", "View", StringComparison.Ordinal);
        Type? viewType = Type.GetType(viewName);

        if (viewType is null) return new TextBlock { Text = "Not Found: " + viewName };
        Control view = Activator.CreateInstance(viewType) as Control
                       ?? throw new InvalidOperationException(
                           $"View '{viewName}' could not be instantiated as a Control."
                       );
        return view;
    }

    public bool Match(object? data)
    {
        return data is ViewModelBase;
    }
}