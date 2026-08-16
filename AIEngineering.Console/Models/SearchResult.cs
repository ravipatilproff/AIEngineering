using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIEngineering.Console.Models
{
    public class SearchResult
    {
        public DocumentChunk Chunk { get; set; } = null!;
        public double Score { get; set; }
    }
}
