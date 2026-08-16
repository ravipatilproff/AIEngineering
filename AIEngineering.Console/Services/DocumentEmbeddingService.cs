using AIEngineering.Console.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIEngineering.Console.Services
{
    public class DocumentEmbeddingService : IDocumentEmbeddingService
    {
        private readonly IEmbeddingService _embeddingService;

        public DocumentEmbeddingService(IEmbeddingService embeddingService)
        {
            _embeddingService = embeddingService;
        }

        public async Task EmbedChunksAsync(List<DocumentChunk> chunks)
        {
            foreach (var chunk in chunks)
            {
                chunk.Embedding =
                    await _embeddingService.CreateEmbeddingAsync(
                        chunk.Content);
            }
        }
    }
}
