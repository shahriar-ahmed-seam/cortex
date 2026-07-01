using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Cortex.Models;
using Cortex.Services;
using Cortex.Views;

namespace Cortex.ViewModels;

/// <summary>
/// Top-level ViewModel managing navigation and conversation history.
/// </summary>
public partial class MainViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;

    [ObservableProperty]
    private string _appTitle = "Cortex";

    [ObservableProperty]
    private bool _isOllamaConnected;

    [ObservableProperty]
    private Conversation? _selectedConversation;

    public ObservableCollection<Conversation> Conversations { get; } = [];

    public MainViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;

        // Start with a default conversation
        var defaultConversation = new Conversation { Title = "New Chat" };
        Conversations.Add(defaultConversation);
        SelectedConversation = defaultConversation;
    }

    [RelayCommand]
    private void NewChat()
    {
        var conversation = new Conversation { Title = "New Chat" };
        Conversations.Add(conversation);
        SelectedConversation = conversation;
        _navigationService.NavigateTo(typeof(ChatPage), conversation);
    }

    [RelayCommand]
    private void NavigateToChat()
    {
        _navigationService.NavigateTo(typeof(ChatPage), SelectedConversation);
    }

    [RelayCommand]
    private void NavigateToSettings()
    {
        _navigationService.NavigateTo(typeof(SettingsPage));
    }

    partial void OnSelectedConversationChanged(Conversation? value)
    {
        if (value is not null)
        {
            _navigationService.NavigateTo(typeof(ChatPage), value);
        }
    }
}
