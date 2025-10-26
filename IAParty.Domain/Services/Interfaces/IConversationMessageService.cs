using IAParty.Domain.Entities;
using MongoDB.Bson;

namespace IAParty.Domain.Services.Interfaces
{
    public interface IConversationMessageService
    {
        Task AddAsync(ConversationMessage conversation, CancellationToken cancellationToken = default);

        Task<IEnumerable<ConversationMessage>> GetAsync(
            ObjectId personaId,
            ObjectId profileId,
            CancellationToken cancellationToken = default);
    }
}
