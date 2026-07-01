using Cortex.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Cortex.Views;

/// <summary>
/// Settings page for configuring Ollama connection, model, and RAG parameters.
/// </summary>
public sealed partial class SettingsPage : Page
{
    public SettingsViewModel ViewModel { get; }

    public SettingsPage()
    {
        ViewModel = App.Services.GetRequiredService<SettingsViewModel>();
        InitializeComponent();
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        // Auto-check connection when the page opens
        await ViewModel.CheckConnectionCommand.ExecuteAsync(null);
    }
}
