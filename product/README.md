# Cortex — Local AI Assistant for Windows 11

A native Windows 11 AI assistant powered by **Ollama** and **WinUI 3** with Fluent Design.
Your data never leaves your machine.

## Features

- **Mica Material** backdrop with custom title bar
- **NavigationView** sidebar for conversation history
- **Streaming chat** with Ollama (gemma2:4b or any local model)
- **RAG (Retrieval-Augmented Generation)** — drag a PDF onto the app and chat with it
- **In-memory vector store** with cosine similarity search
- **Windows Toast Notifications**
- **MVVM architecture** with full Dependency Injection

## Prerequisites

1. **Windows 10/11** (build 17763+)
2. **.NET 8 SDK** (or later)
3. **Ollama** — [https://ollama.ai](https://ollama.ai)

### Pull the required models:

```powershell
ollama pull gemma2:4b
ollama pull nomic-embed-text
```

## Build & Run

```powershell
# Make sure Ollama is running
ollama serve

# Build and run the app


```

## Project Structure

```
Cortex/
├── Models/
│   ├── AppSettings.cs          # App configuration
│   ├── ChatMessage.cs          # Chat message model
│   ├── Conversation.cs         # Conversation with history
│   └── DocumentChunk.cs        # RAG document chunk + embedding
├── Services/
│   ├── IOllamaService.cs       # Ollama API interface
│   ├── OllamaService.cs        # Streaming chat + embeddings
│   ├── INavigationService.cs   # Page navigation interface
│   ├── NavigationService.cs    # Frame-based navigation
│   ├── IRagService.cs          # RAG interface
│   ├── RagService.cs           # Document ingestion + retrieval
│   ├── IVectorStore.cs         # Vector store interface
│   ├── InMemoryVectorStore.cs  # Cosine similarity search
│   ├── PdfParserService.cs     # PDF text extraction + chunking
│   └── NotificationService.cs  # Windows Toast notifications
├── ViewModels/
│   ├── MainViewModel.cs        # Navigation + conversation list
│   ├── ChatViewModel.cs        # Chat logic + RAG integration
│   └── SettingsViewModel.cs    # Settings management
├── Views/
│   ├── ChatPage.xaml/.cs       # Chat UI with message bubbles
│   └── SettingsPage.xaml/.cs   # Settings UI
├── Converters/
│   ├── BoolToVisibilityConverter.cs
│   ├── RelativeTimeConverter.cs
│   └── StreamingToTextConverter.cs
├── Helpers/
│   └── ChatTemplateSelector.cs # User vs Assistant bubble templates
├── MainWindow.xaml/.cs         # Mica + NavigationView shell
├── App.xaml/.cs                # DI container setup
└── Cortex.csproj               # Project file
```

## Architecture

- **MVVM** via CommunityToolkit.Mvvm
- **Dependency Injection** via Microsoft.Extensions.DependencyInjection
- **Ollama REST API** for chat streaming and embeddings
- **PdfPig** for PDF text extraction
- **In-memory vector store** for RAG (no external DB required)

## Configuration

Open Settings in the app to configure:

- Ollama endpoint (default: `http://localhost:11434`)
- Chat model (default: `gemma2:4b`)
- Embedding model (default: `nomic-embed-text`)
- Temperature, chunk size, context window

## License

MIT
