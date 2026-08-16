using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIEngineering.Console.Models
{
    public class ChatRequest
    {
        public IReadOnlyList<ChatMessage> Messages { get; init; } = [];

        public string? SystemPrompt { get; init; }

        public IReadOnlyList<DocumentChunk> Context { get; init; } = [];

        public float Temperature { get; init; } = 0.7f;
    }
}
