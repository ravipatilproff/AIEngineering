using AIEngineering.Console.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIEngineering.Console.Services
{
    public class ConversationService : IConversationService
    {
        private readonly Dictionary<Guid, Conversation> _conversations = new();

        public void AddAssistantMessage(Conversation conversation, string message)
        {
            ChatMessage chatMessage = CreateChatMessage(message, ChatRole.Assistant);
            conversation.Messages.Add(chatMessage);
        }

        public Conversation CreateConversation(string title)
        {
            Conversation conversation = CreateConversationModel(title);
            _conversations.Add(conversation.Id, conversation);
            return conversation;
        }


        public void AddUserMessage(Conversation conversation, string message)
        {
            ChatMessage chatMessage = CreateChatMessage(message, ChatRole.User);
            conversation.Messages.Add(chatMessage);
        }

        public Conversation GetConversation(Guid conversationId)
        {
            if (!_conversations.TryGetValue(conversationId, out var conversation))
            {
                throw new InvalidOperationException(
                    $"Conversation '{conversationId}' was not found.");
            }

            return conversation;
        }


        private ChatMessage CreateChatMessage(string message, ChatRole role)
        {
            return new() { Role = role, Content = message };
        }
        private Conversation CreateConversationModel(string title)
        {
            return new Conversation { Id = Guid.NewGuid(), Title = title };
        }

    }
}
