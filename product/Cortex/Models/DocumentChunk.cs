namespace Cortex.Models;

/// <summary>
/// A chunk of text extracted from a document, with its vector embedding.
/// Used for RAG (Retrieval-Augmented Generation).
/// </summary>
public class DocumentChunk
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Content { get; set; } = string.Empty;
    public string SourceFile { get; set; } = string.Empty;
    public int PageNumber { get; set; }
    public int ChunkIndex { get; set; }
    public float[] Embedding { get; set; } = [];

    /// <summary>
    /// Cosine similarity score (set during retrieval).
    /// </summary>
    public double Score { get; set; }
}
