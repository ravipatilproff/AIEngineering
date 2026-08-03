using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIEngineering.Console.Models
{
    public class Conversation
    {
        public Guid Id { get; set; }
        public string Title { get; set; }= string.Empty;
        public List<ChatMessage> Messages { get; set; } = new();
    }
}
