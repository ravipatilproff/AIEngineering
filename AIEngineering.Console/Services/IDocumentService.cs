using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIEngineering.Console.Services
{
    public interface IDocumentService
    {
        Task<string> LoadDocumentAsync(string filePath);
    }
}
