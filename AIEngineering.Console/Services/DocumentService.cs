using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIEngineering.Console.Services
{
    public class DocumentService : IDocumentService
    {
        public async Task<string> LoadDocumentAsync(string filePath)
        {
            return await File.ReadAllTextAsync(filePath);
        }
    }
}
