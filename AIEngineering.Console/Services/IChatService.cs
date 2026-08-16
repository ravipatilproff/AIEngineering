using AIEngineering.Console.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIEngineering.Console.Services
{
    public interface IChatService
    {
        Task<string> AskAsync(ChatRequest chatRequest);
        Task<List<string>> ListModelsAsync();   
    }
}
