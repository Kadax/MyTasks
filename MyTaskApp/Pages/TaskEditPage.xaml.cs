using MyTaskApp.Models;
using MyTaskApp.Services;

namespace MyTaskApp.Pages;

public partial class TaskEditPage : ContentPage
{
    private readonly ApiService _api;
    private readonly MyTask? _task;
    private readonly bool _isNew;

    private List<Status> _statuses = new();
    private List<TypeTask> _types = new();
    private List<ExecutorTask> _executors = new();

    public TaskEditPage(MyTask? task)
    {
        InitializeComponent();
        _api = ServiceHelper.GetService<ApiService>();
        _task = task;
        _isNew = task is null;

        Title = _isNew ? "Новая задача" : "Редактирование";
        if (_isNew)
            ToolbarItems.Remove(DeleteToolbar);
        InfoLabel.IsVisible = !_isNew;

        if (task != null)
        {
            TitleEntry.Text = task.title;
            DescriptionEditor.Text = task.description;
            PlannedEntry.Text = task.plannedTime > 0 ? task.plannedTime.ToString() : "";
            FixedSwitch.IsToggled = task.isFixed == true;

            if (task.deadline.HasValue)
            {
                NoDeadlineCheck.IsChecked = false;
                DeadlinePicker.Date = task.deadline.Value.Date;
            }

            InfoLabel.Text = $"Создана: {task.createAt:dd.MM.yyyy HH:mm} · Обновлена: {task.updateAt:dd.MM.yyyy HH:mm}";
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadReferenceAsync();
    }

    private async Task LoadReferenceAsync()
    {
        try
        {
            _statuses = await _api.GetStatusesAsync();
            _types = await _api.GetTypesAsync();
            _executors = await _api.GetExecutorsAsync();

            StatusPicker.ItemsSource = _statuses.Select(s => s.name).ToList();
            ExecutorPicker.ItemsSource = new[] { "Без исполнителя" }.Concat(_executors.Select(e => e.name)).ToList();
            TypePicker.ItemsSource = new[] { "Без типа" }.Concat(_types.Select(t => t.name)).ToList();

            if (_task != null)
            {
                var si = _statuses.FindIndex(s => s.id == _task.statusId);
                StatusPicker.SelectedIndex = si >= 0 ? si : 0;
                if (_task.executorId.HasValue)
                {
                    var ei = _executors.FindIndex(e => e.id == _task.executorId);
                    ExecutorPicker.SelectedIndex = ei >= 0 ? ei + 1 : 0;
                }
                else
                {
                    ExecutorPicker.SelectedIndex = 0;
                }
                if (_task.taskTypesId.HasValue)
                {
                    var ti = _types.FindIndex(t => t.id == _task.taskTypesId);
                    TypePicker.SelectedIndex = ti >= 0 ? ti + 1 : 0;
                }
                else
                {
                    TypePicker.SelectedIndex = 0;
                }
            }
            else
            {
                StatusPicker.SelectedIndex = 0;
                ExecutorPicker.SelectedIndex = 0;
                TypePicker.SelectedIndex = 0;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ошибка", "Не удалось загрузить справочники: " + ex.Message, "ОК");
        }
    }

    private void OnNoDeadlineChanged(object? sender, CheckedChangedEventArgs e)
        => DeadlinePicker.IsEnabled = !e.Value;

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        var title = TitleEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            await DisplayAlertAsync("Ошибка", "Укажите название задачи", "ОК");
            return;
        }

        if (StatusPicker.SelectedIndex < 0 || _statuses.Count == 0)
        {
            await DisplayAlertAsync("Ошибка", "Выберите статус задачи", "ОК");
            return;
        }

        var task = _task ?? new MyTask();
        task.title = title;
        task.description = string.IsNullOrWhiteSpace(DescriptionEditor.Text) ? null : DescriptionEditor.Text.Trim();
        task.deadline = NoDeadlineCheck.IsChecked ? null : DeadlinePicker.Date;
        task.plannedTime = int.TryParse(PlannedEntry.Text, out var planned) ? Math.Max(0, planned) : 0;
        task.statusId = _statuses[StatusPicker.SelectedIndex].id;
        task.executorId = ExecutorPicker.SelectedIndex > 0 ? _executors[ExecutorPicker.SelectedIndex - 1].id : null;
        task.taskTypesId = TypePicker.SelectedIndex > 0 ? _types[TypePicker.SelectedIndex - 1].id : null;
        task.isFixed = FixedSwitch.IsToggled;

        SetBusy(true);
        try
        {
            if (_isNew)
                await _api.CreateTaskAsync(task);
            else
                await _api.UpdateTaskAsync(task.id, task);

            await Navigation.PopAsync();
        }
        catch (ApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            await GoToLoginAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ошибка", "Не удалось сохранить задачу: " + ex.Message, "ОК");
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (_task == null)
            return;

        var ok = await DisplayAlertAsync("Удалить",
            $"Удалить задачу «{_task.title}» без возможности восстановления?", "Удалить", "Отмена");
        if (!ok)
            return;

        try
        {
            await _api.DeleteTaskAsync(_task.id);
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ошибка", "Не удалось удалить задачу: " + ex.Message, "ОК");
        }
    }

    private void SetBusy(bool busy)
    {
        SaveButton.IsEnabled = !busy;
        SaveButton.Text = busy ? "Сохранение..." : "Сохранить";
    }

    private async Task GoToLoginAsync()
    {
        _api.Logout();
        if (Application.Current?.Windows.Count > 0)
            Application.Current.Windows[0].Page = new NavigationPage(new LoginPage());
        await Task.CompletedTask;
    }
}
