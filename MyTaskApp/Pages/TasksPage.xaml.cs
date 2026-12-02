using System.Collections.ObjectModel;
using System.Windows.Input;
using MyTaskApp.Models;
using MyTaskApp.Services;

namespace MyTaskApp.Pages;

public partial class TasksPage : ContentPage
{
    private readonly ApiService _api;
    private readonly ObservableCollection<TaskItem> _items = new();
    private List<Status> _statuses = new();
    private bool _loaded;

    public TasksPage(string? userName = null)
    {
        InitializeComponent();
        _api = ServiceHelper.GetService<ApiService>();
        TasksList.ItemsSource = _items;
        GreetingLabel.Text = userName is null ? "Задачи" : $"Задачи · {userName}";
    }

    public ICommand ChangeStatusCommand => new Command<TaskItem>(async (item) => await ChangeStatusAsync(item));
    public ICommand AddTimeCommand => new Command<TaskItem>(async (item) => await AddTimeAsync(item));
    public ICommand ArchiveCommand => new Command<TaskItem>(async (item) => await ArchiveAsync(item));

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!_loaded)
        {
            _loaded = true;
            await LoadDataAsync();
        }
        else
        {
            await LoadTasksAsync();
        }
    }

    private async Task LoadDataAsync()
    {
        await LoadTasksAsync();
        try
        {
            _statuses = await _api.GetStatusesAsync();
        }
        catch
        {
            // статусы подгрузим при смене статуса
        }
    }

    private async Task LoadTasksAsync()
    {
        SetBusy(true);
        try
        {
            var tasks = await _api.GetTasksAsync();
            _items.Clear();
            foreach (var t in tasks.OrderBy(t => t.orderNumber))
                _items.Add(new TaskItem(t));
        }
        catch (ApiException ex)
        {
            if (ex.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                await GoToLoginAsync();
            else
                await DisplayAlertAsync("Ошибка", "Не удалось загрузить задачи: " + ex.Message, "ОК");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ошибка", "Не удалось загрузить задачи: " + ex.Message, "ОК");
        }
        finally
        {
            SetBusy(false);
            RefreshView.IsRefreshing = false;
        }
    }

    private async void OnRefreshing(object? sender, EventArgs e)
        => await LoadTasksAsync();

    private async void OnAddClicked(object? sender, EventArgs e)
        => await Navigation.PushAsync(new TaskEditPage(null));

    private async void OnSettingsClicked(object? sender, EventArgs e)
        => await Navigation.PushAsync(new SettingsPage());

    private async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is TaskItem item)
        {
            TasksList.SelectedItem = null;
            await Navigation.PushAsync(new TaskEditPage(item.Task));
        }
    }

    private async Task ChangeStatusAsync(TaskItem item)
    {
        if (_statuses.Count == 0)
        {
            try { _statuses = await _api.GetStatusesAsync(); }
            catch (Exception ex) { await DisplayAlertAsync("Ошибка", ex.Message, "ОК"); return; }
        }

        var names = _statuses.Select(s => s.name ?? "").ToArray();
        var pick = await DisplayActionSheetAsync($"Статус: {item.StatusName}", "Отмена", null, names);
        if (string.IsNullOrEmpty(pick) || pick == "Отмена")
            return;

        var status = _statuses.FirstOrDefault(s => s.name == pick);
        if (status == null)
            return;

        try
        {
            await _api.ChangeStatusAsync(item.Task.id, status.id);
            item.Task.statusId = status.id;
            item.Task.status = status;
            item.Refresh();
        }
        catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            await GoToLoginAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ошибка", "Не удалось изменить статус: " + ex.Message, "ОК");
        }
    }

    private async Task AddTimeAsync(TaskItem item)
    {
        var input = await DisplayPromptAsync(
            "Затраченное время",
            $"Сколько минут добавлено к задаче «{item.Title}»?",
            "Добавить", "Отмена", "например 30",
            maxLength: 6, keyboard: Keyboard.Numeric, initialValue: "0");

        if (string.IsNullOrWhiteSpace(input))
            return;

        if (!int.TryParse(input, out var minutes) || minutes <= 0)
        {
            await DisplayAlertAsync("Ошибка", "Введите целое положительное число минут", "ОК");
            return;
        }

        try
        {
            var total = await _api.AddTimeSpentAsync(item.Task.id, minutes);
            item.Task.totalTime = total;
            item.Refresh();
        }
        catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            await GoToLoginAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ошибка", "Не удалось сохранить время: " + ex.Message, "ОК");
        }
    }

    private async Task ArchiveAsync(TaskItem item)
    {
        var ok = await DisplayAlertAsync("Архивировать",
            $"Переместить задачу «{item.Title}» в архив?", "Архив", "Отмена");
        if (!ok)
            return;

        try
        {
            await _api.ArchiveTaskAsync(item.Task.id);
            _items.Remove(item);
        }
        catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            await GoToLoginAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ошибка", "Не удалось архивировать: " + ex.Message, "ОК");
        }
    }

    private void SetBusy(bool busy)
    {
        BusyIndicator.IsRunning = busy;
        BusyIndicator.IsVisible = busy;
    }

    private async Task GoToLoginAsync()
    {
        _api.Logout();
        if (Application.Current?.Windows.Count > 0)
            Application.Current.Windows[0].Page = new NavigationPage(new LoginPage());
        await Task.CompletedTask;
    }
}
