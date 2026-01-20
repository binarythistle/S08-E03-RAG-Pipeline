Console.WriteLine("RAG Pipeline - Text Chunking Demo");
Console.WriteLine("==================================\n");

// Configuration
const int chunkSize = 250;
const int overlapPercentage = 10;

var chunker = new TextChunker(chunkSize, overlapPercentage);

// Get all markdown files from DocStore folder
var docStorePath = Path.Combine("..", "DocStore");
var markdownFiles = Directory.GetFiles(docStorePath, "*.md");

Console.WriteLine($"Configuration:");
Console.WriteLine($"  Chunk Size: {chunkSize} characters");
Console.WriteLine($"  Overlap: {overlapPercentage}%");
Console.WriteLine($"  DocStore Path: {Path.GetFullPath(docStorePath)}");
Console.WriteLine($"  Markdown Files Found: {markdownFiles.Length}\n");

// Process each markdown file
var allChunks = new List<TextChunk>();
var totalFiles = 0;

Console.WriteLine("Processing Files:");
Console.WriteLine("----------------\n");

foreach (var filePath in markdownFiles)
{
    try
    {
        var fileName = Path.GetFileName(filePath);
        Console.WriteLine($"Processing: {fileName}...");
        
        var chunks = await chunker.ChunkFileAsync(filePath);
        allChunks.AddRange(chunks);
        totalFiles++;
        
        Console.WriteLine($"  ✓ Created {chunks.Count} chunks");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"  ✗ Error: {ex.Message}");
    }
}

Console.WriteLine($"\nProcessing Summary:");
Console.WriteLine($"  Files Processed: {totalFiles}");
Console.WriteLine($"  Total Chunks Created: {allChunks.Count}");

// Display sample chunks from first file
if (allChunks.Count > 0)
{
    Console.WriteLine("\n\nSample Chunks (First File):");
    Console.WriteLine("---------------------------\n");
    
    var firstFileChunks = allChunks
        .Where(c => c.SourceFile == allChunks.First().SourceFile)
        .Take(3);
    
    foreach (var chunk in firstFileChunks)
    {
        Console.WriteLine($"[{chunk.SourceFile} - Chunk {chunk.Id}] (Length: {chunk.Length})");
        var preview = chunk.Text.Length > 150 
            ? chunk.Text.Substring(0, 150) + "..." 
            : chunk.Text;
        Console.WriteLine($"{preview}");
        Console.WriteLine();
    }
}