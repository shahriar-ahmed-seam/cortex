using CommunityToolkit.Mvvm.ComponentModel;

namespace Cortex.Models;

/// <summary>
/// Represents a single message in a chat conversation.
/// </summary>
public partial class ChatMessage : ObservableObject
{
    [ObservableProperty]
    private string _content = string.Empty;

    [ObservableProperty]
    private ChatRole _role;

    [ObservableProperty]
    private DateTime _timestamp = DateTime.Now;

    [ObservableProperty]
    private bool _isStreaming;

    /// <summary>
    /// Optional RAG context sources used for this message.
    /// </summary>
    [ObservableProperty]
    private string? _ragSources;

    public ChatMessage() { }

    public ChatMessage(ChatRole role, string content)
    {
        Role = role;
        Content = content;
        Timestamp = DateTime.Now;
    }
}

public enum ChatRole
{
    System,
    User,
    Assistant
}
