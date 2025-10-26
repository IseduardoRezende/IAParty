using IAParty.Domain.Entities;
using IAParty.Domain.Repositories.Interfaces;
using IAParty.Domain.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Linq.Expressions;

namespace IAParty.Domain.Repositories
{
    public class ConversationMessageRepository(IOptions<MongoConnection> options) : IConversationMessageRepository
    {
        private readonly MongoConnection _connection = options.Value;

        const string Collection = nameof(ConversationMessage);

        public async Task<ConversationMessage> CreateAsync(ConversationMessage conversation, CancellationToken cancellationToken = default)
        {
            var collection = _connection.Connect<ConversationMessage>(Collection);
            await collection.InsertOneAsync(conversation, cancellationToken: cancellationToken);
            return conversation;
        }

        public async Task<long> LongCountAsync(ObjectId profileId, ObjectId personId, CancellationToken cancellationToken = default)
        {
            var collection = _connection.Connect<ConversationMessage>(Collection);

            return await collection.CountDocumentsAsync(c => c.ProfileId == profileId && c.PersonaId == personId,
                cancellationToken: cancellationToken);
        }

        public async Task<bool> DeleteAsync(ObjectId id, CancellationToken cancellationToken = default)
        {
            var collection = _connection.Connect<ConversationMessage>(Collection);
            var result = await collection.DeleteOneAsync(c => c.Id == id, cancellationToken);
            return result.DeletedCount > 0;
        }

        public async Task<IEnumerable<ConversationMessage>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var collection = _connection.Connect<ConversationMessage>(Collection);
            var results = await collection.FindAsync(_ => true, cancellationToken: cancellationToken);
            return await results.ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<ConversationMessage>> GetAsync(Expression<Func<ConversationMessage, bool>> expression, CancellationToken cancellationToken = default)
        {
            var collection = _connection.Connect<ConversationMessage>(Collection);
            var results = await collection.FindAsync(expression, cancellationToken: cancellationToken);
            return await results.ToListAsync(cancellationToken);
        }

        public async Task<ConversationMessage> GetOneAsync(ObjectId id, CancellationToken cancellationToken = default)
        {
            var collection = _connection.Connect<ConversationMessage>(Collection);
            var results = await collection.FindAsync(c => c.Id == id, cancellationToken: cancellationToken);
            return await results.FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<ConversationMessage> UpdateAsync(ConversationMessage conversation, CancellationToken cancellationToken = default)
        {
            var collection = _connection.Connect<ConversationMessage>(Collection);
            var filter = Builders<ConversationMessage>.Filter.Eq(nameof(conversation.Id), conversation.Id);
            _ = await collection.ReplaceOneAsync(filter, conversation, cancellationToken: cancellationToken);
            return conversation;
        }
    }
}
