using AIEngineering.Console.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIEngineering.Console.Services
{
    public class PromptBuilder : IPromptBuilder
    {
        public ChatRequest Build(Conversation conversation, IReadOnlyList<DocumentChunk> relevantChunks)
        {
            var context = string.Join(
            "\n\n",
            relevantChunks.Select(x => x.Content));

            var messages = conversation.Messages.ToList();
            var currentQuestion = messages.Last().Content;
            messages[^1]=new ChatMessage
            {
                Role = ChatRole.User,
                Content = $"""
                Context:
                {context}

                Question:
                {currentQuestion}
                """
            };

            return new ChatRequest()
            {
                Messages = messages,
                Temperature = 0.2f,
                //SystemPrompt =""
                SystemPrompt = $""" 
                You are a question-answering assistant.

                IMPORTANT RULES:
                1. Answer ONLY using the provided context.
                2. Do NOT use your general knowledge.
                3. Do NOT make assumptions.
                4. If the answer is not explicitly available in the context,
                   say "I don't have enough information in the provided documents."
                5. Keep the answer concise.
                """
            };
        }
    }
}
