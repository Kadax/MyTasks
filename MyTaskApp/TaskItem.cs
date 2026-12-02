using MyTaskApp.Models;

namespace MyTaskApp;

public class TaskItem : ObservableObject
{
    public MyTask Task { get; }

    public TaskItem(MyTask task)
    {
        Task = task;
        Refresh();
    }

    public string Title => Task.title ?? "Без названия";

    public string? Description => Task.description;

    public string TypeName => Task.typeTask?.name ?? "Без типа";

    public Color TypeColor
    {
        get
        {
            var c = Task.typeTask?.color;
            if (!string.IsNullOrWhiteSpace(c))
            {
                try { return Color.FromArgb(c); } catch { }
            }
            return Colors.Transparent;
        }
    }

    public bool HasType => Task.taskTypesId.HasValue;

    public string StatusName => Task.status?.name ?? "—";

    public Color StatusColor
    {
        get
        {
            var name = StatusName.ToLowerInvariant();
            if (name.Contains("done") || name.Contains("готов")) return Colors.Green;
            if (name.Contains("progress") || name.Contains("работе")) return Colors.Orange;
            if (name.Contains("blocked") || name.Contains("блок")) return Colors.Red;
            if (name.Contains("test") || name.Contains("тест")) return Colors.Teal;
            return Colors.Gray;
        }
    }

    public string DeadlineText =>
        Task.deadline.HasValue ? Task.deadline.Value.ToString("dd.MM.yyyy") : "Без срока";

    public bool HasDeadline => Task.deadline.HasValue;

    public string ExecutorName => Task.executor?.name ?? "Без исполнителя";

    public string TimeText => $"⏱ {Task.totalTime} / {Task.plannedTime} мин";

    public string FixedText => Task.isFixed == true ? "📌" : "";

    public void Refresh()
    {
        OnPropertyChanged(nameof(Title));
        OnPropertyChanged(nameof(Description));
        OnPropertyChanged(nameof(TypeName));
        OnPropertyChanged(nameof(TypeColor));
        OnPropertyChanged(nameof(HasType));
        OnPropertyChanged(nameof(StatusName));
        OnPropertyChanged(nameof(StatusColor));
        OnPropertyChanged(nameof(DeadlineText));
        OnPropertyChanged(nameof(HasDeadline));
        OnPropertyChanged(nameof(ExecutorName));
        OnPropertyChanged(nameof(TimeText));
        OnPropertyChanged(nameof(FixedText));
    }
}

public abstract class ObservableObject : System.ComponentModel.INotifyPropertyChanged
{
    public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(name));
}
