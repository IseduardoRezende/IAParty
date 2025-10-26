using Microsoft.Extensions.AI;
using MongoDB.Bson;

namespace IAParty.Domain.Services.Interfaces
{
    public interface IContextService
    {
        void AddMemory(ChatMessage chatMessage);

        void AddMemories(params IEnumerable<ChatMessage> chatMessages);

        void SetPersonaMemory(ObjectId personaId, ChatMessage chatMessage);

        void SetProfileMemory(ObjectId profileId, ChatMessage chatMessage);

        List<ChatMessage> GetContext();

        List<ChatMessage> GetFullContext(ObjectId personaId, ObjectId profileId);

        ChatMessage GetPersonaMemory(ObjectId personaId);

        ChatMessage GetProfileMemory(ObjectId profileId);
    }
}
