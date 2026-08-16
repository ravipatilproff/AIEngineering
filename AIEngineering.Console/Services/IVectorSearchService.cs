using AIEngineering.Console.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIEngineering.Console.Services
{
    public interface IVectorSearchService
    {
        Task<List<SearchResult>> SearchAsync(
            string query,
            IReadOnlyList<DocumentChunk> chunks,
            int topK);
    }
}
