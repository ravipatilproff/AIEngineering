using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIEngineering.Console.Models
{
    public class DocumentChunk
    {
        public string Id { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public string Source { get; set; } = string.Empty;
        public double[] Embedding { get; set; } = Array.Empty<double>();
    }
}
