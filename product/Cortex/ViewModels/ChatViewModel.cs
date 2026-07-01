using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Cortex.Models;
using Cortex.Services;
using Microsoft.UI.Dispatching;
using Windows.Storage.Pickers;

namespace Cortex.ViewModels;

/// <summary>
/// ViewModel for the Chat page. Handles message sending, streaming, and RAG.
/// </summary>
public partial class ChatViewModel : ObservableObject
{
    private readonly IOllamaService _ollamaService;
    private readonly IRagService _ragService;
    private readonly NotificationService _notificationService;
    private readonly AppSettings _settings;
    private readonly DispatcherQueue _dispatcherQueue;
    private CancellationTokenSource? _streamCts;

    [ObservableProperty]
    private string _userInput = string.Empty;

    [ObservableProperty]
    private bool _isSending;

    [ObservableProperty]
    private bool _isLoadingDocument;

    [ObservableProperty]
    private string _statusText = "Ready";

    [ObservableProperty]
    private int _documentChunkCount;

    [ObservableProperty]
    private Conversation _currentConversation = new();

    public ObservableCollection<ChatMessage> Messages => CurrentConversation.Messages;

    public ChatViewModel(
        IOllamaService ollamaService,
        IRagService ragService,
        NotificationService notificationService,
        AppSettings settings)
    {
        _ollamaService = ollamaService;
        _ragService = ragService;
        _notificationService = notificationService;
        _settings = settings;
        _dispatcherQueue = DispatcherQueue.GetForCurrentThread();
    }

    /// <summary>
    /// Loads a conversation into this ViewModel.
    /// </summary>
    public void LoadConversation(Conversation conversation)
    {
        CurrentConversation = conversation;
        OnPropertyChanged(nameof(Messages));
    }

    [RelayCommand(CanExecute = nameof(CanSend))]
    private async Task SendMessageAsync()
    {
        if (string.IsNullOrWhiteSpace(UserInput)) return;

        var userText = UserInput.Trim();
        UserInput = string.Empty;
        IsSending = true;
        StatusText = "Thinking...";

        // Add user message
        var userMessage = new ChatMessage(ChatRole.User, userText);
        _dispatcherQueue.TryEnqueue(() => Messages.Add(userMessage));

        // Create assistant message for streaming
        var assistantMessage = new ChatMessage(ChatRole.Assistant, string.Empty) { IsStreaming = true };
        _dispatcherQueue.TryEnqueue(() => Messages.Add(assistantMessage));

        _streamCts = new CancellationTokenSource();

        try
        {
            // Build the message list for the API call
            var apiMessages = new List<ChatMessage>();

            // Add system prompt with RAG context if documents are loaded
            if (_ragService.ChunkCount > 0)
            {
                var augmentedPrompt = await _ragService.BuildAugmentedPromptAsync(
                    userText, _settings.MaxContextChunks, _streamCts.Token);

                apiMessages.Add(new ChatMessage(ChatRole.System,
                    "You are Cortex, a helpful AI assistant. Answer questions based on the provided document context when available."));

                // Replace the last user message content with the augmented version
                apiMessages.AddRange(Messages
                    .Where(m => m != assistantMessage && m != userMessage)
                    .TakeLast(10)); // Keep last 10 messages for context window
                apiMessages.Add(new ChatMessage(ChatRole.User, augmentedPrompt));
            }
            else
            {
                apiMessages.Add(new ChatMessage(ChatRole.System,
                    "You are Cortex, a helpful and knowledgeable AI assistant running locally on the user's Windows PC. Be concise but thorough."));
                apiMessages.AddRange(Messages.Where(m => m != assistantMessage).TakeLast(20));
            }

            // Stream the response
            await foreach (var token in _ollamaService.StreamChatAsync(
                apiMessages, _settings.DefaultModel, _settings.Temperature, _streamCts.Token))
            {
                _dispatcherQueue.TryEnqueue(() =>
                {
                    assistantMessage.Content += token;
                });
            }

            assistantMessage.IsStreaming = false;
            StatusText = "Ready";

            // Auto-title the conversation from the first exchange
            if (CurrentConversation.Title == "New Chat" && Messages.Count >= 2)
            {
                var title = userText.Length > 40 ? userText[..40] + "…" : userText;
                CurrentConversation.Title = title;
            }

            CurrentConversation.LastModified = DateTime.Now;
        }
        catch (OperationCanceledException)
        {
            assistantMessage.Content += " [Cancelled]";
            assistantMessage.IsStreaming = false;
            StatusText = "Cancelled";
        }
        catch (HttpRequestException)
        {
            assistantMessage.Content = "⚠️ Cannot reach Ollama. Make sure `ollama serve` is running.";
            assistantMessage.IsStreaming = false;
            StatusText = "Ollama unavailable";
            _notificationService.ShowOllamaUnavailable();
        }
        catch (Exception ex)
        {
            assistantMessage.Content = $"⚠️ Error: {ex.Message}";
            assistantMessage.IsStreaming = false;
            StatusText = "Error";
        }
        finally
        {
            IsSending = false;
            _streamCts?.Dispose();
            _streamCts = null;
        }
    }

    private bool CanSend() => !IsSending && !string.IsNullOrWhiteSpace(UserInput);

    [RelayCommand]
    private void StopGeneration()
    {
        _streamCts?.Cancel();
    }

    [RelayCommand]
    private async Task LoadDocumentAsync()
    {
        try
        {
            var picker = new FileOpenPicker();
            picker.FileTypeFilter.Add(".pdf");
            picker.FileTypeFilter.Add(".txt");
            picker.FileTypeFilter.Add(".md");
            picker.SuggestedStartLocation = PickerLocationId.DocumentsLibrary;

            // Initialize the picker with the window handle
            var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.MainWindow);
            WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);

            var file = await picker.PickSingleFileAsync();
            if (file is null) return;

            IsLoadingDocument = true;
            StatusText = $"Loading {file.Name}...";

            var chunkCount = await _ragService.IngestDocumentAsync(file.Path);
            DocumentChunkCount = _ragService.ChunkCount;

            CurrentConversation.LoadedDocuments.Add(file.Name);

            // Add a system message about the loaded document
            var systemMsg = new ChatMessage(ChatRole.Assistant,
                $"📄 **{file.Name}** loaded successfully ({chunkCount} chunks). You can now ask questions about this document.");
            _dispatcherQueue.TryEnqueue(() => Messages.Add(systemMsg));

            StatusText = $"Ready — {DocumentChunkCount} chunks loaded";
            _notificationService.ShowDocumentLoaded(file.Name, chunkCount);
        }
        catch (Exception ex)
        {
            StatusText = $"Error loading document: {ex.Message}";
        }
        finally
        {
            IsLoadingDocument = false;
        }
    }

    [RelayCommand]
    private void ClearChat()
    {
        _dispatcherQueue.TryEnqueue(() => Messages.Clear());
        StatusText = "Chat cleared";
    }

    [RelayCommand]
    private void ClearDocuments()
    {
        _ragService.ClearDocuments();
        DocumentChunkCount = 0;
        StatusText = "Documents cleared";
    }

    partial void OnUserInputChanged(string value)
    {
        SendMessageCommand.NotifyCanExecuteChanged();
    }

    partial void OnIsSendingChanged(bool value)
    {
        SendMessageCommand.NotifyCanExecuteChanged();
    }
}
