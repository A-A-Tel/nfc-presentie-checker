using System.Runtime.InteropServices;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Frontend.App.MainWindow;
using Frontend.App.Pages.Dashboard;
using Frontend.Extensions;
using Frontend.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Frontend;

public class Application : Avalonia.Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        ServiceCollection serviceCollection = new();

        serviceCollection
            .AddViewModels()
            .AddApplicationServices();

        IServiceProvider services = serviceCollection.BuildServiceProvider();
        MainWindowViewModel main = services.GetRequiredService<MainWindowViewModel>();
        INavigationService navigation = services.GetRequiredService<INavigationService>();
        navigation.NavigateToAsync<DashboardViewModel>().GetAwaiter().GetResult();

        switch (ApplicationLifetime)
        {
            case IClassicDesktopStyleApplicationLifetime desktop:
                desktop.MainWindow = new MainWindowView { DataContext = main };
                break;
            case ISingleViewApplicationLifetime single:
                single.MainView = new MainWindowView { DataContext = main };
                break;
            default:
                throw new PlatformNotSupportedException($"{RuntimeInformation.OSDescription} is not supported.");
        }

        base.OnFrameworkInitializationCompleted();
    }
}