namespace Cortex.Models;

/// <summary>
/// Application-level settings persisted between sessions.
/// </summary>
public class AppSettings
{
    public string OllamaEndpoint { get; set; } = "http://localhost:11434";
    public string DefaultModel { get; set; } = "gemma2:4b";
    public string EmbeddingModel { get; set; } = "nomic-embed-text";
    public int MaxContextChunks { get; set; } = 5;
    public int ChunkSize { get; set; } = 500;
    public int ChunkOverlap { get; set; } = 50;
    public bool MinimizeToTray { get; set; } = true;
    public bool SendOnEnter { get; set; } = true;
    public double Temperature { get; set; } = 0.7;
}
