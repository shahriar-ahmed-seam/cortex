using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;

namespace Cortex.Services;

/// <summary>
/// Handles Windows Toast Notifications for user alerts.
/// </summary>
public sealed class NotificationService
{
    private bool _initialized;

    public void Initialize()
    {
        if (_initialized) return;

        try
        {
            AppNotificationManager.Default.NotificationInvoked += OnNotificationInvoked;
            AppNotificationManager.Default.Register();
            _initialized = true;
        }
        catch
        {
            // Notifications may not be available in all environments
        }
    }

    /// <summary>
    /// Shows a simple toast notification.
    /// </summary>
    public void ShowNotification(string title, string message)
    {
        if (!_initialized) return;

        try
        {
            var builder = new AppNotificationBuilder()
                .AddText(title)
                .AddText(message);

            AppNotificationManager.Default.Show(builder.BuildNotification());
        }
        catch
        {
            // Silently fail if notifications are unavailable
        }
    }

    /// <summary>
    /// Shows a notification that a document has been loaded.
    /// </summary>
    public void ShowDocumentLoaded(string fileName, int chunkCount)
    {
        ShowNotification(
            "📄 Document Loaded",
            $"{fileName} processed into {chunkCount} chunks for RAG.");
    }

    /// <summary>
    /// Shows a notification that Ollama is not available.
    /// </summary>
    public void ShowOllamaUnavailable()
    {
        ShowNotification(
            "⚠️ Ollama Offline",
            "Cannot reach Ollama. Make sure 'ollama serve' is running.");
    }

    private void OnNotificationInvoked(AppNotificationManager sender, AppNotificationActivatedEventArgs args)
    {
        // Handle notification activation (e.g., bring window to front)
    }

    public void Unregister()
    {
        if (_initialized)
        {
            AppNotificationManager.Default.Unregister();
        }
    }
}
