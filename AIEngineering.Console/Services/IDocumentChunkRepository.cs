using AIEngineering.Console.Models;

namespace AIEngineering.Console.Services;

public interface IDocumentChunkRepository
{
    Task AddAsync(DocumentChunk chunk);

    Task AddRangeAsync(
        IReadOnlyList<DocumentChunk> chunks);

    Task<List<SearchResult>> SearchAsync(float[] embedding, int topK);
    Task DeleteBySourceAsync(string source);
}