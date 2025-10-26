using IAParty.Domain.Services.Interfaces;
using Microsoft.Extensions.AI;
using MongoDB.Bson;

namespace IAParty.Domain.Services
{
    public class ContextService : IContextService
    {
        private readonly List<ChatMessage> _chatMessages = [];
        private readonly Dictionary<ObjectId, ChatMessage> _personaChatMessage = [];
        private readonly Dictionary<ObjectId, ChatMessage> _profileChatMessage = [];

        //TODO Add context collection
        //TODO Handle Memories with aditional properties

        public void AddMemory(ChatMessage chatMessage)
        {
            ArgumentNullException.ThrowIfNull(chatMessage);
            _chatMessages.Add(chatMessage);
        }

        public void AddMemories(params IEnumerable<ChatMessage> chatMessages)
        {
            ArgumentNullException.ThrowIfNull(chatMessages);
            _chatMessages.AddRange(chatMessages);
        }

        public void SetPersonaMemory(ObjectId personaId, ChatMessage chatMessage)
        {
            ArgumentNullException.ThrowIfNull(chatMessage);
            _personaChatMessage[personaId] = chatMessage;
        }

        public ChatMessage GetPersonaMemory(ObjectId personaId)
        {
            return _personaChatMessage[personaId];
        }

        public void SetProfileMemory(ObjectId profileId, ChatMessage chatMessage)
        {
            ArgumentNullException.ThrowIfNull(chatMessage);
            _profileChatMessage[profileId] = chatMessage;
        }

        public ChatMessage GetProfileMemory(ObjectId profileId)
        {
            return _profileChatMessage[profileId];
        }

        public List<ChatMessage> GetFullContext(ObjectId personaId, ObjectId profileId)
        {
            if (!_personaChatMessage.TryGetValue(personaId, out var personaMessage) ||
                !_profileChatMessage.TryGetValue(profileId, out var profileMessage))
            {
                throw new ArgumentException("Could not get full context.");
            }

            //TODO return only chat message by context
            return [personaMessage, profileMessage, .. _chatMessages];
        }

        public List<ChatMessage> GetContext()
        {
            return _chatMessages;
        }
    }
}
