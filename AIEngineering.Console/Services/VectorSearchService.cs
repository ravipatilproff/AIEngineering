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

        public VectorSearchService(IEmbeddingService embeddingService)
        {
            _embeddingService = embeddingService;
        }

        public async Task<List<SearchResult>> SearchAsync(string query, IReadOnlyList<DocumentChunk> chunks, int topK)
        {
            var queryEmbedding =
                await _embeddingService.CreateEmbeddingAsync(query);

            return chunks
                .Select(chunk => new SearchResult
                {
                    Chunk = chunk,
                    Score = CosineSimilarity(
                        queryEmbedding,
                        chunk.Embedding)
                })
                .OrderByDescending(x => x.Score)
                .Take(topK)
                .ToList();
        }

        private static double CosineSimilarity(
            double[] vectorA,
            double[] vectorB)
        {
            if (vectorA.Length != vectorB.Length)
            {
                throw new ArgumentException(
                    "Vectors must have the same dimensions.");
            }

            double dotProduct = 0;
            double magnitudeA = 0;
            double magnitudeB = 0;

            for (int i = 0; i < vectorA.Length; i++)
            {
                dotProduct += vectorA[i] * vectorB[i];

                magnitudeA += vectorA[i] * vectorA[i];
                magnitudeB += vectorB[i] * vectorB[i];
            }

            if (magnitudeA == 0 || magnitudeB == 0)
            {
                return 0;
            }

            return dotProduct /
                   (Math.Sqrt(magnitudeA) * Math.Sqrt(magnitudeB));
        }
    }
}
