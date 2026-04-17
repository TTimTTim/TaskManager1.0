using System.Collections;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using TaskManager.Models;
using TaskManager.Services;
using TaskStatus = TaskManager.Models.TaskStatus;

namespace TaskManager.ViewModels;

public partial class MainViewModel : ObservableObject, INotifyDataErrorInfo
{
    private readonly ITaskStorageService _storage;
    private readonly List<TaskItem> _allTasks = new();
    [ObservableProperty] private ObservableCollection<TaskItem> _tasks = new();
    [ObservableProperty] private TaskItem? _selectedTask;
    [ObservableProperty] private string _formName = string.Empty;
    [ObservableProperty] private string _formDescription = string.Empty;
    [ObservableProperty] private DateTime _formDate = DateTime.Now;
    [ObservableProperty] private TaskStatus _formStatus = TaskStatus.New;
    [ObservableProperty] private TaskPriority _formPriority = TaskPriority.Medium;
    [ObservableProperty] private bool _isEditing;
    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private TaskStatus? _filterStatus;
    [ObservableProperty] private TaskPriority? _filterPriority;
    [ObservableProperty] private string _sortBy = "Date";
    private readonly Dictionary<string, List<string>> _errors = new();
    public bool HasErrors => _errors.Count > 0;
    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;
    public System.Collections.Generic.IEnumerable<Models.TaskStatus> StatusValues => 
        Enum.GetValues<Models.TaskStatus>();

    public System.Collections.Generic.IEnumerable<Models.TaskPriority> PriorityValues => 
        Enum.GetValues<Models.TaskPriority>();

    public IEnumerable GetErrors(string? propertyName)
    {
        if (string.IsNullOrEmpty(propertyName) || !_errors.ContainsKey(propertyName))
            return Enumerable.Empty<string>();
        return _errors[propertyName];
    }

    private void AddError(string propertyName, string error)
    {
        if (!_errors.ContainsKey(propertyName)) _errors[propertyName] = new();
        if (!_errors[propertyName].Contains(error))
        {
            _errors[propertyName].Add(error);
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
        }
    }

    private void ClearErrors(string propertyName)
    {
        if (_errors.Remove(propertyName))
            ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
    }

    public MainViewModel(ITaskStorageService storage)
    {
        _storage = storage;
        LoadTasksAsync();
    }

    private async void LoadTasksAsync()
    {
        var loaded = await _storage.LoadAsync();
        _allTasks.Clear();
        _allTasks.AddRange(loaded);
        ApplyFiltersAndSort();
    }

    private void ApplyFiltersAndSort()
    {
        var query = _allTasks.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(SearchText))
            query = query.Where(t => t.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                                     (t.Description?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ?? false));
        if (FilterStatus.HasValue) query = query.Where(t => t.Status == FilterStatus.Value);
        if (FilterPriority.HasValue) query = query.Where(t => t.Priority == FilterPriority.Value);
        query = SortBy == "Name" ? query.OrderBy(t => t.Name) : query.OrderByDescending(t => t.CreatedAt);
        Tasks.Clear();
        foreach (var t in query) Tasks.Add(t);
    }

    private bool ValidateForm()
    {
        bool isValid = true;
        if (string.IsNullOrWhiteSpace(FormName))
        {
            AddError(nameof(FormName), "Название обязательно");
            isValid = false;
        }
        else { ClearErrors(nameof(FormName)); }

        if (FormDate > DateTime.Now.AddDays(1))
        {
            AddError(nameof(FormDate), "Дата не может быть в далёком будущем");
            isValid = false;
        }
        else { ClearErrors(nameof(FormDate)); }

        return isValid;
    }

    [RelayCommand]
    private void AddTask()
    {
        if (!ValidateForm()) return;

        var task = new TaskItem
        {
            Name = FormName.Trim(),
            Description = FormDescription.Trim(),
            CreatedAt = FormDate,
            Status = FormStatus,
            Priority = FormPriority
        };

        _allTasks.Add(task);
        ResetForm();
        ApplyFiltersAndSort();
        SaveAsync();
    }

    [RelayCommand]
    private void UpdateTask()
    {
        if (SelectedTask == null || !ValidateForm()) return;

        SelectedTask.Name = FormName.Trim();
        SelectedTask.Description = FormDescription.Trim();
        SelectedTask.CreatedAt = FormDate;
        SelectedTask.Status = FormStatus;
        SelectedTask.Priority = FormPriority;

        ResetForm();
        ApplyFiltersAndSort();
        SaveAsync();
    }

    [RelayCommand]
    private void DeleteTask()
    {
        if (SelectedTask == null) return;
        _allTasks.Remove(SelectedTask);
        ResetForm();
        ApplyFiltersAndSort();
        SaveAsync();
    }

    [RelayCommand]
    private void ApplyFilters() => ApplyFiltersAndSort();

    private async void SaveAsync() => await _storage.SaveAsync(_allTasks);

    private void ResetForm()
    {
        IsEditing = false;
        SelectedTask = null;
        FormName = string.Empty;
        FormDescription = string.Empty;
        FormDate = DateTime.Now;
        FormStatus = TaskStatus.New;
        FormPriority = TaskPriority.Medium;
        ClearErrors(nameof(FormName));
        ClearErrors(nameof(FormDate));
    }

    partial void OnSelectedTaskChanged(TaskItem? value)
    {
        if (value != null)
        {
            IsEditing = true;
            FormName = value.Name;
            FormDescription = value.Description ?? string.Empty;
            FormDate = value.CreatedAt;
            FormStatus = value.Status;
            FormPriority = value.Priority;
        }
        else { ResetForm(); }
    }

    partial void OnSearchTextChanged(string value) => ApplyFiltersAndSort();
    partial void OnFilterStatusChanged(TaskStatus? value) => ApplyFiltersAndSort();
    partial void OnFilterPriorityChanged(TaskPriority? value) => ApplyFiltersAndSort();
    partial void OnSortByChanged(string value) => ApplyFiltersAndSort();
}