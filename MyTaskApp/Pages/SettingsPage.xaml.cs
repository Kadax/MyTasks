using MyTaskApp.Services;

namespace MyTaskApp.Pages;

public partial class SettingsPage : ContentPage
{
    private readonly ApiService _api;

    public SettingsPage()
    {
        InitializeComponent();
        _api = ServiceHelper.GetService<ApiService>();
        BaseUrlEntry.Text = _api.BaseUrl;
        UserLabel.Text = $"Пользователь: {_api.CurrentUserName ?? "—"} · {_api.CurrentUserEmail ?? "—"}";
    }

    private async void OnSaveUrlClicked(object? sender, EventArgs e)
    {
        var url = BaseUrlEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(url))
        {
            await DisplayAlertAsync("Ошибка", "Введите адрес сервера", "ОК");
            return;
        }

        _api.BaseUrl = url;
        await DisplayAlertAsync("Готово", "Адрес сервера сохранён", "ОК");
    }

    private async void OnChangePassClicked(object? sender, EventArgs e)
    {
        var oldPass = OldPassEntry.Text;
        var newPass = NewPassEntry.Text;

        if (string.IsNullOrWhiteSpace(oldPass) || string.IsNullOrWhiteSpace(newPass))
        {
            await DisplayAlertAsync("Ошибка", "Заполните оба поля пароля", "ОК");
            return;
        }

        try
        {
            await _api.ChangePasswordAsync(oldPass, newPass);
            OldPassEntry.Text = "";
            NewPassEntry.Text = "";
            await DisplayAlertAsync("Готово", "Пароль изменён", "ОК");
        }
        catch (ApiException ex)
        {
            await DisplayAlertAsync("Ошибка", ex.Message, "ОК");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ошибка", "Не удалось сменить пароль: " + ex.Message, "ОК");
        }
    }

    private async void OnLogoutClicked(object? sender, EventArgs e)
    {
        _api.Logout();
        if (Application.Current?.Windows.Count > 0)
            Application.Current.Windows[0].Page = new NavigationPage(new LoginPage());
        await Task.CompletedTask;
    }
}
