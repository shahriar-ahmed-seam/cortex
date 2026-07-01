using Cortex.Services;
using Cortex.ViewModels;
using Cortex.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI;
using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using WinRT.Interop;

namespace Cortex;

/// <summary>
/// Main application window with Mica backdrop, custom title bar, and NavigationView.
/// </summary>
public sealed partial class MainWindow : Window
{
    private MainViewModel? _viewModel;
    private INavigationService? _navigationService;
    private AppWindow? _appWindow;

    public MainWindow()
    {
        try
        {
            InitializeComponent();

            // Apply Mica backdrop first (before any service resolution)
            SetupMicaBackdrop();

            // Setup custom title bar
            SetupTitleBar();

            // Defer everything else until after window is fully loaded
            RootGrid.Loaded += MainWindow_Loaded;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error initializing MainWindow: {ex}");
            throw;
        }
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            // Resolve services from DI after window is loaded
            _viewModel = App.Services.GetRequiredService<MainViewModel>();
            _navigationService = App.Services.GetRequiredService<INavigationService>();

            // Wire up the navigation frame
            _navigationService.Frame = ContentFrame;

            // Check Ollama connection
            _ = CheckOllamaConnectionAsync();

            // Navigate to chat page by default
            ContentFrame.Navigate(typeof(ChatPage), _viewModel.SelectedConversation);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in MainWindow_Loaded: {ex}");
            // Show error to user
            DispatcherQueue.TryEnqueue(() =>
            {
                StatusIndicator.Fill = new SolidColorBrush(Microsoft.UI.Colors.Red);
                StatusText.Text = "Initialization Error";
            });
        }
    }

    /// <summary>
    /// Enables the Mica Material backdrop for the translucent glass effect.
    /// Falls back to DesktopAcrylicBackdrop if Mica is not supported.
    /// </summary>
    private void SetupMicaBackdrop()
    {
        if (MicaController.IsSupported())
        {
            SystemBackdrop = new MicaBackdrop { Kind = MicaKind.Base };
        }
        else if (DesktopAcrylicController.IsSupported())
        {
            SystemBackdrop = new DesktopAcrylicBackdrop();
        }
    }

    /// <summary>
    /// Configures the modern custom title bar (no old-school title bar).
    /// </summary>
    private void SetupTitleBar()
    {
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);

        // Get the AppWindow for additional title bar configuration
        var hwnd = WindowNative.GetWindowHandle(this);
        var windowId = Win32Interop.GetWindowIdFromWindow(hwnd);
        _appWindow = AppWindow.GetFromWindowId(windowId);

        if (_appWindow?.TitleBar is { } titleBar)
        {
            // Transparent title bar buttons to match Mica
            titleBar.ButtonBackgroundColor = Colors.Transparent;
            titleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
            titleBar.ButtonHoverBackgroundColor = Windows.UI.Color.FromArgb(25, 255, 255, 255);
            titleBar.ButtonPressedBackgroundColor = Windows.UI.Color.FromArgb(50, 255, 255, 255);
        }
    }

    /// <summary>
    /// Checks if Ollama is running and updates the status indicator.
    /// </summary>
    private async Task CheckOllamaConnectionAsync()
    {
        if (_viewModel == null) return;

        try
        {
            var ollamaService = App.Services.GetRequiredService<IOllamaService>();
            var isConnected = await ollamaService.IsAvailableAsync();

            _viewModel.IsOllamaConnected = isConnected;

            DispatcherQueue.TryEnqueue(() =>
            {
                if (isConnected)
                {
                    StatusIndicator.Fill = new SolidColorBrush(Microsoft.UI.Colors.LimeGreen);
                    StatusText.Text = "Ollama Connected";
                }
                else
                {
                    StatusIndicator.Fill = new SolidColorBrush(Microsoft.UI.Colors.OrangeRed);
                    StatusText.Text = "Ollama Offline";
                }
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error checking Ollama connection: {ex}");
            
            DispatcherQueue.TryEnqueue(() =>
            {
                StatusIndicator.Fill = new SolidColorBrush(Microsoft.UI.Colors.OrangeRed);
                StatusText.Text = "Ollama Offline";
            });
        }
    }

    /// <summary>
    /// Handles navigation selection changes in the sidebar.
    /// </summary>
    private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (_viewModel == null) return;

        if (args.IsSettingsSelected)
        {
            ContentFrame.Navigate(typeof(SettingsPage));
            return;
        }

        if (args.SelectedItem is NavigationViewItem item)
        {
            var tag = item.Tag?.ToString();

            if (tag == "NewChat")
            {
                _viewModel.NewChatCommand.Execute(null);
                // Deselect the "New Chat" button so it can be tapped again
                NavView.SelectedItem = null;
                return;
            }
        }

        // Default: navigate to chat
        ContentFrame.Navigate(typeof(ChatPage), _viewModel.SelectedConversation);
    }
}
