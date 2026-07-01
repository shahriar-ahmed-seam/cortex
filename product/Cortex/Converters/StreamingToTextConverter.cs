using Microsoft.UI.Xaml.Data;

namespace Cortex.Converters;

/// <summary>
/// Returns a streaming indicator or timestamp text based on streaming state.
/// </summary>
public sealed class StreamingToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is bool isStreaming && isStreaming)
        {
            return "typing...";
        }
        return string.Empty;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        throw new NotImplementedException();
    }
}
