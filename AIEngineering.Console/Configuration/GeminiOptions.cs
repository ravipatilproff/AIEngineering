using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIEngineering.Console.Configuration
{
    public class GeminiOptions
    {
        public const string SectionName = "Gemini";
        public string ApiKey { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string EmbeddingModel { get; set; } = string.Empty;

    }
}
