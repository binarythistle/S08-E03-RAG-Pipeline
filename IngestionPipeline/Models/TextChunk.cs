/// <summary>
/// Represents a chunk of text with metadata
/// </summary>
public class TextChunk
{
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public int StartPosition { get; set; }
    public int EndPosition { get; set; }
    public int Length { get; set; }
    public string? SourceFile { get; set; }

    public override string ToString()
    {
        return $"Chunk {Id}: {Text.Substring(0, Math.Min(50, Text.Length))}... ({Length} chars)";
    }
}