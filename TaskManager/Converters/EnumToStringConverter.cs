using System.Globalization;
using System.Windows.Data;
using TaskManager.Models;
using TaskStatus = TaskManager.Models.TaskStatus;

namespace TaskManager.Converters;

public class EnumToStringConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value switch
        {
            TaskStatus.New => "Новое",
            TaskStatus.InProgress => "В процессе",
            TaskStatus.Completed => "Выполнено",
            TaskStatus.Cancelled => "Отменено",
            
            TaskPriority.Low => "Маловажное",
            TaskPriority.Medium => "Немаловажное",
            TaskPriority.High => "Важное",
            
            _ => value?.ToString() ?? string.Empty
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value switch
        {
            "Новое" => TaskStatus.New,
            "В процессе" => TaskStatus.InProgress,
            "Выполнено" => TaskStatus.Completed,
            "Отменено" => TaskStatus.Cancelled,
            
            "Маловажное" => TaskPriority.Low,
            "Немаловажное" => TaskPriority.Medium,
            "Важное" => TaskPriority.High,
            
            _ => Enum.Parse(targetType, value?.ToString() ?? string.Empty)
        };
    }
}