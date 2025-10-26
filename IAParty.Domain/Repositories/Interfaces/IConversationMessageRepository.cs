using IAParty.Domain.Entities;
using MongoDB.Bson;
using System.Linq.Expressions;

namespace IAParty.Domain.Repositories.Interfaces
{
    public interface IConversationMessageRepository
    {
        Task<IEnumerable<ConversationMessage>> GetAllAsync(CancellationToken cancellationToken = default);
        
        Task<IEnumerable<ConversationMessage>> GetAsync(
            Expression<Func<ConversationMessage, bool>> expression, 
            CancellationToken cancellationToken = default);

        Task<ConversationMessage> GetOneAsync(ObjectId id, CancellationToken cancellationToken = default);

        Task<ConversationMessage> CreateAsync(ConversationMessage conversation, CancellationToken cancellationToken = default);

        Task<ConversationMessage> UpdateAsync(ConversationMessage conversation, CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(ObjectId id, CancellationToken cancellationToken = default);
        
        Task<long> LongCountAsync(ObjectId profileId, ObjectId personId, CancellationToken cancellationToken = default);
    }
}
