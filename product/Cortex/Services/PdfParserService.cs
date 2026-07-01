using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace Cortex.Services;

/// <summary>
/// Extracts text from PDF files and splits it into chunks for embedding.
/// </summary>
public sealed class PdfParserService
{
    /// <summary>
    /// Extracts all text from a PDF, page by page.
    /// </summary>
    public IReadOnlyList<(int PageNumber, string Text)> ExtractText(string filePath)
    {
        var pages = new List<(int, string)>();

        using var document = PdfDocument.Open(filePath);
        foreach (var page in document.GetPages())
        {
            var text = page.Text;
            if (!string.IsNullOrWhiteSpace(text))
            {
                pages.Add((page.Number, text.Trim()));
            }
        }

        return pages;
    }

    /// <summary>
    /// Splits text into overlapping chunks of approximately the specified size.
    /// </summary>
    public IReadOnlyList<string> ChunkText(string text, int chunkSize = 500, int overlap = 50)
    {
        if (string.IsNullOrWhiteSpace(text)) return [];
        if (chunkSize <= 0) throw new ArgumentException("Chunk size must be positive.", nameof(chunkSize));

        var chunks = new List<string>();
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        int start = 0;
        while (start < words.Length)
        {
            var end = Math.Min(start + chunkSize, words.Length);
            var chunk = string.Join(' ', words[start..end]);

            if (!string.IsNullOrWhiteSpace(chunk))
            {
                chunks.Add(chunk);
            }

            start += chunkSize - overlap;
            if (start >= words.Length) break;
        }

        return chunks;
    }
}
