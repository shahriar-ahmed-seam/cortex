using Cortex.Models;
using Cortex.Services;
using Cortex.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;

namespace Cortex;

/// <summary>
/// Application entry point with dependency injection setup.
/// Registers all services, ViewModels, and configuration.
/// </summary>
public partial class App : Application
{
    private static ServiceProvider? _serviceProvider;
    private static Window? _mainWindow;

    /// <summary>
    /// Global access to the DI service provider.
    /// </summary>
    public static IServiceProvider Services =>
        _serviceProvider ?? throw new InvalidOperationException("Services not configured.");

    /// <summary>
    /// Global access to the main window (needed for file pickers, etc.).
    /// </summary>
    public static Window MainWindow =>
        _mainWindow ?? throw new InvalidOperationException("Main window not created.");

    public App()
    {
        InitializeComponent();
        ConfigureServices();

        // Handle unhandled exceptions to prevent crashes
        UnhandledException += App_UnhandledException;
    }

    private void App_UnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        try
        {
            // Log the exception (you can add proper logging here)
            System.Diagnostics.Debug.WriteLine($"Unhandled exception: {e.Exception}");
            System.Diagnostics.Debug.WriteLine($"Stack trace: {e.Exception.StackTrace}");
        }
        catch
        {
            // Ignore any errors in the exception handler itself
        }
        
        // Mark as handled to prevent crash
        e.Handled = true;
    }

    /// <summary>
    /// Configures the dependency injection container with all services.
    /// </summary>
    private static void ConfigureServices()
    {
        var services = new ServiceCollection();

        // ── Configuration ────────────────────────────────────
        var settings = new AppSettings();
        services.AddSingleton(settings);

        // ── HTTP Client for Ollama ───────────────────────────
        services.AddHttpClient<IOllamaService, OllamaService>(client =>
        {
            client.BaseAddress = new Uri(settings.OllamaEndpoint);
            client.Timeout = TimeSpan.FromMinutes(5); // Long timeout for large model responses
        });

        // ── Services ─────────────────────────────────────────
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IVectorStore, InMemoryVectorStore>();
        services.AddSingleton<PdfParserService>();
        services.AddSingleton<IRagService, RagService>();
        services.AddSingleton<NotificationService>();

        // ── ViewModels ───────────────────────────────────────
        services.AddSingleton<MainViewModel>();
        services.AddTransient<ChatViewModel>();
        services.AddTransient<SettingsViewModel>();

        _serviceProvider = services.BuildServiceProvider();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        try
        {
            // Create and activate the main window first
            _mainWindow = new MainWindow();
            _mainWindow.Activate();

            // Initialize notification service after window is created
            var notificationService = Services.GetRequiredService<NotificationService>();
            notificationService.Initialize();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in OnLaunched: {ex}");
            throw;
        }
    }
}
