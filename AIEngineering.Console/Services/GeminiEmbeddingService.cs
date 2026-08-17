using AIEngineering.Console.Configuration;
using Google.GenAI;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Google.Apis.Requests.BatchRequest;

namespace AIEngineering.Console.Services
{
    public class GeminiEmbeddingService : IEmbeddingService
    {
        private readonly GeminiOptions _options;
        private readonly Client _client;
        private readonly IChunkingService _chunkingService;
        public GeminiEmbeddingService(IOptions<GeminiOptions> options)
        {
            _options = options.Value;
            _client = new Client(apiKey: _options.ApiKey);
        }
        public async Task<float[]> CreateEmbeddingAsync(string text)
        {
            var response = await _client.Models.EmbedContentAsync(
                model: _options.EmbeddingModel,
                contents: text
            );
            return response.Embeddings[0].Values.Select(x => (float)x).ToArray();
        }
    }
}
