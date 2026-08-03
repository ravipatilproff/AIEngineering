using AIEngineering.Console.Configuration;
using AIEngineering.Console.Models;
using Google.GenAI;
using Google.GenAI.Types;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public async Task<string> AskAsync(IReadOnlyList<ChatMessage> messages)
        {
            var response = await _client.Models.GenerateContentAsync(
                model: _options.Model,
                contents: CreateContent(messages)
            );
            return response.Text ?? "No response";
        }
        private List<Content> CreateContent(IReadOnlyList<ChatMessage> messages)
        {
            var contents = messages.Select(m => new Content
            {
                Role = MapRole(m.Role),
                Parts = [new Part { Text = m.Content }]
            }).ToList();
            return contents;
        }
        private string MapRole(Role role)
        {
            return role switch
            {
                Role.User => "user",
                Role.Assistant => "model",
                _ => throw new NotSupportedException($"Role '{role}' is not supported.")
            };
        }
    }
}
