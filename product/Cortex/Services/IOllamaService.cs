using Cortex.Models;

namespace Cortex.Services;

/// <summary>
/// Interface for communicating with a local Ollama instance.
/// </summary>
public interface IOllamaService
{
    /// <summary>
    /// Streams a chat completion token-by-token.
    /// </summary>
    IAsyncEnumerable<string> StreamChatAsync(
        IEnumerable<ChatMessage> messages,
        string model = "gemma2:4b",
        double temperature = 0.7,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Generates a vector embedding for the given text.
    /// </summary>
    Task<float[]> GetEmbeddingAsync(string text, string model = "nomic-embed-text", CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if the Ollama server is reachable.
    /// </summary>
    Task<bool> IsAvailableAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists available models on the Ollama instance.
    /// </summary>
    Task<IReadOnlyList<string>> ListModelsAsync(CancellationToken cancellationToken = default);
}
