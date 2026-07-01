using Microsoft.UI.Xaml.Data;

namespace Cortex.Converters;

/// <summary>
/// Converts a DateTime to a friendly relative time string (e.g. "2 min ago").
/// </summary>
public sealed class RelativeTimeConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is not DateTime dt) return string.Empty;

        var span = DateTime.Now - dt;

        return span.TotalSeconds switch
        {
            < 60 => "just now",
            < 3600 => $"{(int)span.TotalMinutes}m ago",
            < 86400 => $"{(int)span.TotalHours}h ago",
            _ => dt.ToString("MMM d, h:mm tt")
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        throw new NotImplementedException();
    }
}
