using System.Text;
using Cortex.Models;

namespace Cortex.Services;

/// <summary>
/// RAG (Retrieval-Augmented Generation) service.
/// Orchestrates PDF parsing → chunking → embedding → vector storage → retrieval.
/// </summary>
public sealed class RagService : IRagService
{
    private readonly IOllamaService _ollamaService;
    private readonly IVectorStore _vectorStore;
    private readonly PdfParserService _pdfParser;
    private readonly AppSettings _settings;

    public int ChunkCount => _vectorStore.Count;

    public RagService(
        IOllamaService ollamaService,
        IVectorStore vectorStore,
        PdfParserService pdfParser,
        AppSettings settings)
    {
        _ollamaService = ollamaService;
        _vectorStore = vectorStore;
        _pdfParser = pdfParser;
        _settings = settings;
    }

    /// <inheritdoc/>
    public async Task<int> IngestDocumentAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException("Document not found.", filePath);

        var extension = Path.GetExtension(filePath).ToLowerInvariant();
        var pages = extension switch
        {
            ".pdf" => _pdfParser.ExtractText(filePath),
            ".txt" or ".md" => [(1, await File.ReadAllTextAsync(filePath, cancellationToken))],
            _ => throw new NotSupportedException($"File type '{extension}' is not supported. Use PDF, TXT, or MD files.")
        };

        var chunks = new List<DocumentChunk>();
        int chunkIndex = 0;

        foreach (var (pageNumber, text) in pages)
        {
            var textChunks = _pdfParser.ChunkText(text, _settings.ChunkSize, _settings.ChunkOverlap);

            foreach (var chunkText in textChunks)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var embedding = await _ollamaService.GetEmbeddingAsync(
                    chunkText, _settings.EmbeddingModel, cancellationToken);

                chunks.Add(new DocumentChunk
                {
                    Content = chunkText,
                    SourceFile = Path.GetFileName(filePath),
                    PageNumber = pageNumber,
                    ChunkIndex = chunkIndex++,
                    Embedding = embedding
                });
            }
        }

        _vectorStore.AddRange(chunks);
        return chunks.Count;
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyList<DocumentChunk>> RetrieveContextAsync(
        string query, int topK = 5, CancellationToken cancellationToken = default)
    {
        if (_vectorStore.Count == 0) return [];

        var queryEmbedding = await _ollamaService.GetEmbeddingAsync(
            query, _settings.EmbeddingModel, cancellationToken);

        return _vectorStore.Search(queryEmbedding, topK);
    }

    /// <inheritdoc/>
    public async Task<string> BuildAugmentedPromptAsync(
        string userQuery, int topK = 5, CancellationToken cancellationToken = default)
    {
        var relevantChunks = await RetrieveContextAsync(userQuery, topK, cancellationToken);

        if (relevantChunks.Count == 0) return userQuery;

        var contextBuilder = new StringBuilder();
        contextBuilder.AppendLine("Use the following document excerpts to answer the user's question.");
        contextBuilder.AppendLine("If the answer is not found in the excerpts, say so clearly.");
        contextBuilder.AppendLine();
        contextBuilder.AppendLine("--- DOCUMENT CONTEXT ---");

        foreach (var chunk in relevantChunks)
        {
            contextBuilder.AppendLine($"[Source: {chunk.SourceFile}, Page {chunk.PageNumber}]");
            contextBuilder.AppendLine(chunk.Content);
            contextBuilder.AppendLine();
        }

        contextBuilder.AppendLine("--- END CONTEXT ---");
        contextBuilder.AppendLine();
        contextBuilder.AppendLine($"User Question: {userQuery}");

        return contextBuilder.ToString();
    }

    /// <inheritdoc/>
    public void ClearDocuments()
    {
        _vectorStore.Clear();
    }
}
