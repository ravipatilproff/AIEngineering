using AIEngineering.Console.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIEngineering.Console.Services
{
    public class ChunkingService : IChunkingService
    {
        public List<DocumentChunk> CreateChunks(
    string document,
    string source)
        {
            var paragraphs = document
                .Split(
                    new[] { "\r\n\r\n", "\n\n" },
                    StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();

            var chunks = new List<DocumentChunk>();

            for (int i = 0; i < paragraphs.Count; i++)
            {
                var current = paragraphs[i];

                // Treat a short paragraph as a section heading.
                if (IsHeading(current) && i + 1 < paragraphs.Count)
                {
                    current = $"{current}\n\n{paragraphs[i + 1]}";
                    i++;
                }

                chunks.Add(new DocumentChunk
                {
                    Id = Guid.NewGuid().ToString(),
                    Content = current,
                    Source = source
                });
            }

            return chunks;
        }

        private static bool IsHeading(string text)
        {
            return text.Length < 100 &&
                   !text.EndsWith(".") &&
                   !text.EndsWith("?");
        }
    }
}