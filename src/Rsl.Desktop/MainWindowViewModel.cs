using CommunityToolkit.Mvvm.Input;
using Wpf.Ui;

namespace BitXperts.Games.Rsl.Desktop;

public partial class MainWindowViewModel(INavigationService navigationService)
{
    [RelayCommand]
    private void OnNavigate(string? parameter)
    {
        if (parameter is null)
            return;

        navigationService.Navigate(parameter switch
        {
            "accounts" => typeof(Features.Accounts.AccountsPage),
            "dashboard" => typeof(Features.Dashboard.DashboardPage),
            "settings" => typeof(Features.Settings.SettingsPage),
            _ => typeof(Features.Accounts.AccountsPage)
        });
    }
}
