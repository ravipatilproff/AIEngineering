using AIEngineering.Console.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIEngineering.Console.Services
{
    public interface IPromptBuilder
    {
        ChatRequest Build(Conversation conversation, IReadOnlyList<DocumentChunk> relevantChunks);
    }
}
