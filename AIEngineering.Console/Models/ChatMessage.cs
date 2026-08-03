using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIEngineering.Console.Models
{
    public class ChatMessage
    {
        public Role Role { get; set; }
        public string Content { get; set; } = string.Empty;

    }
}
