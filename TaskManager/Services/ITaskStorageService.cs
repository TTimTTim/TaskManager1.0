using TaskManager.Models;
namespace TaskManager.Services;

public interface ITaskStorageService
{
    Task<List<TaskItem>> LoadAsync();
    Task SaveAsync(List<TaskItem> tasks);
}