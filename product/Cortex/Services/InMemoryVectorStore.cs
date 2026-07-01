using Cortex.Models;

namespace Cortex.Services;

/// <summary>
/// In-memory vector store using cosine similarity for document chunk retrieval.
/// </summary>
public sealed class InMemoryVectorStore : IVectorStore
{
    private readonly List<DocumentChunk> _chunks = [];
    private readonly object _lock = new();

    public int Count
    {
        get { lock (_lock) return _chunks.Count; }
    }

    public void Add(DocumentChunk chunk)
    {
        lock (_lock)
        {
            _chunks.Add(chunk);
        }
    }

    public void AddRange(IEnumerable<DocumentChunk> chunks)
    {
        lock (_lock)
        {
            _chunks.AddRange(chunks);
        }
    }

    public IReadOnlyList<DocumentChunk> Search(float[] queryEmbedding, int topK = 5)
    {
        lock (_lock)
        {
            if (_chunks.Count == 0 || queryEmbedding.Length == 0)
                return [];

            return _chunks
                .Select(chunk => new
                {
                    Chunk = chunk,
                    Score = CosineSimilarity(queryEmbedding, chunk.Embedding)
                })
                .OrderByDescending(x => x.Score)
                .Take(topK)
                .Select(x =>
                {
                    x.Chunk.Score = x.Score;
                    return x.Chunk;
                })
                .ToList();
        }
    }

    public void Clear()
    {
        lock (_lock)
        {
            _chunks.Clear();
        }
    }

    /// <summary>
    /// Computes cosine similarity between two vectors.
    /// Returns value between -1 and 1, where 1 = identical direction.
    /// </summary>
    private static double CosineSimilarity(float[] a, float[] b)
    {
        if (a.Length != b.Length || a.Length == 0) return 0;

        double dotProduct = 0, magnitudeA = 0, magnitudeB = 0;

        for (int i = 0; i < a.Length; i++)
        {
            dotProduct += a[i] * b[i];
            magnitudeA += a[i] * a[i];
            magnitudeB += b[i] * b[i];
        }

        var denominator = Math.Sqrt(magnitudeA) * Math.Sqrt(magnitudeB);
        return denominator == 0 ? 0 : dotProduct / denominator;
    }
}
