using AIEngineering.Console.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIEngineering.Console.Services
{
    public class VectorSearchService : IVectorSearchService
    {
        private readonly IEmbeddingService _embeddingService;
        private readonly IDocumentChunkRepository _documentChunkRepository;

        public VectorSearchService(IEmbeddingService embeddingService, IDocumentChunkRepository documentChunkRepository)
        {
            _embeddingService = embeddingService;
            _documentChunkRepository = documentChunkRepository;
        }

        public async Task<List<SearchResult>> SearchAsync(string query, int topK)
        {
            var queryEmbedding =
                await _embeddingService.CreateEmbeddingAsync(query);

            return await _documentChunkRepository.SearchAsync(
                queryEmbedding,
                topK);
        }
    }
}
