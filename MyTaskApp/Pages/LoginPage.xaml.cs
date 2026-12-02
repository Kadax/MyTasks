using MyTaskApp.Services;

namespace MyTaskApp.Pages;

public partial class LoginPage : ContentPage
{
    private readonly ApiService _api;

    public LoginPage()
    {
        InitializeComponent();
        _api = ServiceHelper.GetService<ApiService>();
        EmailEntry.Text = _api.CurrentUserEmail;
    }

    private async void OnLoginClicked(object? sender, EventArgs e)
    {
        var email = EmailEntry.Text?.Trim();
        var pass = PasswordEntry.Text;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(pass))
        {
            await DisplayAlertAsync("Вход", "Введите email и пароль", "ОК");
            return;
        }

        SetBusy(true);
        try
        {
            var user = await _api.LoginAsync(email, pass, RememberSwitch.IsChecked);
            if (Application.Current?.Windows.Count > 0)
                Application.Current.Windows[0].Page = new NavigationPage(new TasksPage(user?.name));
        }
        catch (ApiException ex)
        {
            await DisplayAlertAsync("Ошибка входа", ex.Message, "ОК");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ошибка", "Не удалось подключиться к серверу: " + ex.Message, "ОК");
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        LoginButton.IsEnabled = !busy;
        BusyIndicator.IsRunning = busy;
        BusyIndicator.IsVisible = busy;
    }
}
