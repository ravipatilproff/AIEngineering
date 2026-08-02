using AIEngineering.Console.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Google.GenAI;

namespace AIEngineering.Console.Services
{
    public class GeminiChatService : IChatService
    {
        private readonly GeminiOptions _options;
        private readonly Client _client;

        public GeminiChatService(IOptions<GeminiOptions> options)
        {
            _options = options.Value;
            _client = new Client(apiKey: _options.ApiKey);
        }
        public async Task<string> AskAsync(string prompt)
        {
            var response = await _client.Models.GenerateContentAsync(
                model: _options.Model,
                contents: prompt
            );
            return response.Text ?? "No response";
        }
    }
}
