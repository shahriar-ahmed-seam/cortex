using Cortex.Models;
using Cortex.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Navigation;
using Windows.ApplicationModel.DataTransfer;

namespace Cortex.Views;

/// <summary>
/// The main chat interface page with message list, input, and drag-drop support for PDFs.
/// </summary>
public sealed partial class ChatPage : Page
{
    public ChatViewModel ViewModel { get; }

    public ChatPage()
    {
        ViewModel = App.Services.GetRequiredService<ChatViewModel>();
        InitializeComponent();

        // Enable drag-and-drop for PDFs
        AllowDrop = true;
        DragOver += OnDragOver;
        Drop += OnDrop;
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);

        if (e.Parameter is Conversation conversation)
        {
            ViewModel.LoadConversation(conversation);
        }
    }

    /// <summary>
    /// Send on Enter key (Shift+Enter for new line).
    /// </summary>
    private void MessageInput_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == Windows.System.VirtualKey.Enter)
        {
            var shiftState = Microsoft.UI.Input.InputKeyboardSource.GetKeyStateForCurrentThread(
                Windows.System.VirtualKey.Shift);
            bool isShiftPressed = shiftState.HasFlag(Windows.UI.Core.CoreVirtualKeyStates.Down);

            if (!isShiftPressed && ViewModel.SendMessageCommand.CanExecute(null))
            {
                ViewModel.SendMessageCommand.Execute(null);
                e.Handled = true;
            }
        }
    }

    /// <summary>
    /// Visual feedback when dragging files over the chat area.
    /// </summary>
    private void OnDragOver(object sender, DragEventArgs e)
    {
        e.AcceptedOperation = DataPackageOperation.Copy;
        e.DragUIOverride.Caption = "Drop to load document";
        e.DragUIOverride.IsCaptionVisible = true;
        e.DragUIOverride.IsGlyphVisible = true;
    }

    /// <summary>
    /// Handle dropped files — load PDFs/TXTs into the RAG engine.
    /// </summary>
    private async void OnDrop(object sender, DragEventArgs e)
    {
        if (!e.DataView.Contains(StandardDataFormats.StorageItems)) return;

        var items = await e.DataView.GetStorageItemsAsync();
        foreach (var item in items)
        {
            if (item is Windows.Storage.StorageFile file)
            {
                var ext = file.FileType.ToLowerInvariant();
                if (ext is ".pdf" or ".txt" or ".md")
                {
                    await ViewModel.LoadDocumentCommand.ExecuteAsync(null);
                    break; // Load one at a time for now
                }
            }
        }
    }
}
