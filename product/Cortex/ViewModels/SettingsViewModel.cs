using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Cortex.Models;
using Cortex.Services;

namespace Cortex.ViewModels;

/// <summary>
/// ViewModel for the Settings page.
/// </summary>
public partial class SettingsViewModel : ObservableObject
{
    private readonly IOllamaService _ollamaService;
    private readonly AppSettings _settings;

    [ObservableProperty]
    private string _ollamaEndpoint;

    [ObservableProperty]
    private string _selectedModel;

    [ObservableProperty]
    private string _embeddingModel;

    [ObservableProperty]
    private double _temperature;

    [ObservableProperty]
    private int _chunkSize;

    [ObservableProperty]
    private int _chunkOverlap;

    [ObservableProperty]
    private int _maxContextChunks;

    [ObservableProperty]
    private bool _minimizeToTray;

    [ObservableProperty]
    private bool _sendOnEnter;

    [ObservableProperty]
    private bool _isOllamaConnected;

    [ObservableProperty]
    private string _connectionStatus = "Checking...";

    public ObservableCollection<string> AvailableModels { get; } = [];

    public SettingsViewModel(IOllamaService ollamaService, AppSettings settings)
    {
        _ollamaService = ollamaService;
        _settings = settings;

        // Load current settings
        _ollamaEndpoint = settings.OllamaEndpoint;
        _selectedModel = settings.DefaultModel;
        _embeddingModel = settings.EmbeddingModel;
        _temperature = settings.Temperature;
        _chunkSize = settings.ChunkSize;
        _chunkOverlap = settings.ChunkOverlap;
        _maxContextChunks = settings.MaxContextChunks;
        _minimizeToTray = settings.MinimizeToTray;
        _sendOnEnter = settings.SendOnEnter;
    }

    [RelayCommand]
    private async Task CheckConnectionAsync()
    {
        ConnectionStatus = "Connecting...";
        IsOllamaConnected = await _ollamaService.IsAvailableAsync();
        ConnectionStatus = IsOllamaConnected ? "✅ Connected" : "❌ Disconnected";

        if (IsOllamaConnected)
        {
            await RefreshModelsAsync();
        }
    }

    [RelayCommand]
    private async Task RefreshModelsAsync()
    {
        var models = await _ollamaService.ListModelsAsync();
        AvailableModels.Clear();
        foreach (var model in models)
        {
            AvailableModels.Add(model);
        }
    }

    [RelayCommand]
    private void SaveSettings()
    {
        _settings.OllamaEndpoint = OllamaEndpoint;
        _settings.DefaultModel = SelectedModel;
        _settings.EmbeddingModel = EmbeddingModel;
        _settings.Temperature = Temperature;
        _settings.ChunkSize = ChunkSize;
        _settings.ChunkOverlap = ChunkOverlap;
        _settings.MaxContextChunks = MaxContextChunks;
        _settings.MinimizeToTray = MinimizeToTray;
        _settings.SendOnEnter = SendOnEnter;
    }
}
