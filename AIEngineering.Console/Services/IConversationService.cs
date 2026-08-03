using AIEngineering.Console.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIEngineering.Console.Services
{
    public interface IConversationService
    {
        Conversation CreateConversation(string title);
        void AddUserMessage(Conversation conversation,string message);
        void AddAssistantMessage(Conversation conversation, string message);
        Conversation GetConversation(Guid conversationId);
    }
}
