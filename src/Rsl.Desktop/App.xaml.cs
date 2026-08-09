using BitXperts.Games.Rsl.Desktop.Features.Accounts;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using Wpf.Ui;

namespace BitXperts.Games.Rsl.Desktop;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private static readonly IServiceProvider _serviceProvider = new ServiceCollection()
        .AddSingleton<INavigationService, NavigationService>()
        .AddSingleton<MainWindow>()
        .AddSingleton<MainWindowViewModel>()
        .AddTransient<AccountsViewModel>()
        .AddTransient<AccountsPage>()
        .BuildServiceProvider();

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
     
        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }
}
