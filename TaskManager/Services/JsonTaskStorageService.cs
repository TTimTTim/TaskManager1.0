using System.IO;
using System.Text.Json;
using TaskManager.Models;

namespace TaskManager.Services;

public class JsonTaskStorageService : ITaskStorageService
{
    private readonly string _dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TaskManager");
    private readonly string _file = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TaskManager", "tasks.json");
    private readonly JsonSerializerOptions _opts = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };

    public JsonTaskStorageService() => Directory.CreateDirectory(_dir);

    public async Task<List<TaskItem>> LoadAsync()
    {
        if (!File.Exists(_file)) return new();
        var json = await File.ReadAllTextAsync(_file);
        return JsonSerializer.Deserialize<List<TaskItem>>(json, _opts) ?? new();
    }

    public async Task SaveAsync(List<TaskItem> tasks)
    {
        var json = JsonSerializer.Serialize(tasks, _opts);
        await File.WriteAllTextAsync(_file, json);
    }
}