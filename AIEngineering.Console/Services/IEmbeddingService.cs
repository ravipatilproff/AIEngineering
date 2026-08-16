using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIEngineering.Console.Services
{
    public interface IEmbeddingService
    {
        Task<double[]> CreateEmbeddingAsync(string text);
    }
}
