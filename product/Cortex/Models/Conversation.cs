using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Cortex.Models;

/// <summary>
/// Represents a chat conversation with message history.
/// </summary>
public partial class Conversation : ObservableObject
{
    [ObservableProperty]
    private string _id = Guid.NewGuid().ToString();

    [ObservableProperty]
    private string _title = "New Chat";

    [ObservableProperty]
    private DateTime _createdAt = DateTime.Now;

    [ObservableProperty]
    private DateTime _lastModified = DateTime.Now;

    [ObservableProperty]
    private string _model = "gemma2:4b";

    public ObservableCollection<ChatMessage> Messages { get; } = [];

    /// <summary>
    /// List of document file paths loaded into this conversation for RAG.
    /// </summary>
    public ObservableCollection<string> LoadedDocuments { get; } = [];
}
