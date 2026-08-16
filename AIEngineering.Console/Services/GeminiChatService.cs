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
        public async Task<string> AskAsync(ChatRequest chatRequest)
        {
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                try
                {
                    var response = await _client.Models.GenerateContentAsync(
                    model: _options.Model,
                    contents: CreateContent(chatRequest.Messages),
                    config: new GenerateContentConfig()
                    {
                        Temperature = chatRequest.Temperature,
                        SystemInstruction = new Content
                        {
                            Parts =
                            [
                                new Part
                                {
                                    Text = chatRequest.SystemPrompt
                                }
                            ]
                        }
                    });
                    return response.Text ?? "No response";
                }
                catch (Google.GenAI.ServerError) when (attempt < 3)
                {
                    await Task.Delay(TimeSpan.FromSeconds(5 * attempt));
                }
                
            }
            return "Failed to get a response after 3 attempts.";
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
        private string MapRole(ChatRole role)
        {
            return role switch
            {
                ChatRole.User => "user",
                ChatRole.Assistant => "model",
                _ => throw new NotSupportedException($"Role '{role}' is not supported.")
            };
        }
        public async Task<List<string>> ListModelsAsync()
        {
            var models = new List<string>();

            var pager = await _client.Models.ListAsync();

            await foreach (var model in pager)
            {
                if (model.Name?.Contains("embedding", StringComparison.OrdinalIgnoreCase) == true)
                {
                    models.Add($"{model.Name} | {model.DisplayName}");
                }
            }

            return models;
        }
    }
}
