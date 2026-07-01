using Cortex.Models;

namespace Cortex.Services;

/// <summary>
/// Service for Retrieval-Augmented Generation (RAG).
/// Handles document ingestion, chunking, embedding, and context retrieval.
/// </summary>
public interface IRagService
{
    /// <summary>
    /// Ingests a PDF file: parses, chunks, embeds, and stores vectors.
    /// </summary>
    Task<int> IngestDocumentAsync(string filePath, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves the most relevant document chunks for a given query.
    /// </summary>
    Task<IReadOnlyList<DocumentChunk>> RetrieveContextAsync(string query, int topK = 5, CancellationToken cancellationToken = default);

    /// <summary>
    /// Builds an augmented prompt with retrieved context.
    /// </summary>
    Task<string> BuildAugmentedPromptAsync(string userQuery, int topK = 5, CancellationToken cancellationToken = default);

    /// <summary>
    /// Clears all stored document chunks.
    /// </summary>
    void ClearDocuments();

    /// <summary>
    /// Gets the count of stored chunks.
    /// </summary>
    int ChunkCount { get; }
}
