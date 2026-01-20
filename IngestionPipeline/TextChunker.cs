/// <summary>
/// Handles text chunking with configurable size and overlap
/// </summary>
public class TextChunker
{
    private readonly int _chunkSize;
    private readonly int _overlapSize;

    /// <summary>
    /// Creates a new TextChunker
    /// </summary>
    /// <param name="chunkSize">Maximum characters per chunk</param>
    /// <param name="overlapPercentage">Overlap percentage between chunks (0-100)</param>
    public TextChunker(int chunkSize = 250, int overlapPercentage = 10)
    {
        if (chunkSize <= 0)
            throw new ArgumentException("Chunk size must be positive", nameof(chunkSize));
        
        if (overlapPercentage < 0 || overlapPercentage > 100)
            throw new ArgumentException("Overlap percentage must be between 0 and 100", nameof(overlapPercentage));

        _chunkSize = chunkSize;
        _overlapSize = (int)(_chunkSize * (overlapPercentage / 100.0));
    }

    /// <summary>
    /// Splits text into overlapping chunks
    /// </summary>
    /// <param name="text">Input text to chunk</param>
    /// <returns>List of text chunks with metadata</returns>
    public List<TextChunk> ChunkText(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return new List<TextChunk>();

        var chunks = new List<TextChunk>();
        var stepSize = _chunkSize - _overlapSize;
        var position = 0;
        var chunkIndex = 0;

        while (position < text.Length)
        {
            var remainingLength = text.Length - position;
            var currentChunkSize = Math.Min(_chunkSize, remainingLength);
            
            var chunkText = text.Substring(position, currentChunkSize);
            
            // Try to break at word boundaries if we're not at the end
            if (position + currentChunkSize < text.Length)
            {
                var lastSpaceIndex = chunkText.LastIndexOfAny(new[] { ' ', '\n', '\r', '\t', '.', '!', '?' });
                if (lastSpaceIndex > _chunkSize / 2) // Only break if we're past halfway
                {
                    chunkText = chunkText.Substring(0, lastSpaceIndex + 1).TrimEnd();
                }
            }

            chunks.Add(new TextChunk
            {
                Id = chunkIndex,
                Text = chunkText.Trim(),
                StartPosition = position,
                EndPosition = position + chunkText.Length,
                Length = chunkText.Length
            });

            position += stepSize;
            chunkIndex++;

            // Prevent infinite loop if step size is too small
            if (stepSize <= 0)
                break;
        }

        return chunks;
    }

    /// <summary>
    /// Chunks text from a file
    /// </summary>
    /// <param name="filePath">Path to the text file</param>
    /// <returns>List of text chunks with metadata</returns>
    public async Task<List<TextChunk>> ChunkFileAsync(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"File not found: {filePath}");

        var text = await File.ReadAllTextAsync(filePath);
        var chunks = ChunkText(text);

        // Add source file metadata
        foreach (var chunk in chunks)
        {
            chunk.SourceFile = Path.GetFileName(filePath);
        }

        return chunks;
    }
}

