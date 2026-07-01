using Cortex.Models;

namespace Cortex.Services;

/// <summary>
/// In-memory vector store for document chunk embeddings.
/// </summary>
public interface IVectorStore
{
    /// <summary>
    /// Adds a document chunk with its embedding.
    /// </summary>
    void Add(DocumentChunk chunk);

    /// <summary>
    /// Adds multiple document chunks.
    /// </summary>
    void AddRange(IEnumerable<DocumentChunk> chunks);

    /// <summary>
    /// Finds the top-K most similar chunks to the query embedding.
    /// </summary>
    IReadOnlyList<DocumentChunk> Search(float[] queryEmbedding, int topK = 5);

    /// <summary>
    /// Clears all stored chunks.
    /// </summary>
    void Clear();

    /// <summary>
    /// Gets the total number of stored chunks.
    /// </summary>
    int Count { get; }
}
