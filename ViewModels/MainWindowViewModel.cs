using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaskDesk.Data;
using TaskDesk.Models;

namespace TaskDesk.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly AppDbContext _db = new();

    public ObservableCollection<TaskItem> Tasks { get; } = new();

    [ObservableProperty]
    private string newTaskTitle = string.Empty;

    public MainWindowViewModel()
    {
        _db.Database.EnsureCreated();

        foreach (var task in _db.Tasks)
        {
            Tasks.Add(task);
        }
    }

    [RelayCommand]
    private void AddTask()
    {
        if (string.IsNullOrWhiteSpace(NewTaskTitle))
            return;

        var task = new TaskItem
        {
            Title = NewTaskTitle,
            IsCompleted = false
        };

        _db.Tasks.Add(task);
        _db.SaveChanges();

        Tasks.Add(task);
        NewTaskTitle = string.Empty;
    }

    [RelayCommand]
    private void DeleteTask(TaskItem task)
    {
        _db.Tasks.Remove(task);
        _db.SaveChanges();

        Tasks.Remove(task);
    }

    [RelayCommand]
    private void ToggleCompleted(TaskItem task)
    {
        task.IsCompleted = !task.IsCompleted;
        _db.Tasks.Update(task);
        _db.SaveChanges();
    }
}