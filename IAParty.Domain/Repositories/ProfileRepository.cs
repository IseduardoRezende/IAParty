using IAParty.Domain.Entities;
using IAParty.Domain.Repositories.Interfaces;
using IAParty.Domain.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace IAParty.Domain.Repositories
{
    public class ProfileRepository(IOptions<MongoConnection> options) : IProfileRepository
    {
        private readonly MongoConnection _connection = options.Value;

        const string Collection = nameof(Profile);

        public async Task<Profile> CreateAsync(Profile profile, CancellationToken cancellationToken = default)
        {
            var collection = _connection.Connect<Profile>(Collection);
            await collection.InsertOneAsync(profile, cancellationToken: cancellationToken);
            return profile;
        }

        public async Task<bool> DeleteAsync(ObjectId id, CancellationToken cancellationToken = default)
        {
            var collection = _connection.Connect<Profile>(Collection);
            var result = await collection.DeleteOneAsync(c => c.Id == id, cancellationToken);
            return result.DeletedCount > 0;
        }

        public async Task<IEnumerable<Profile>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var collection = _connection.Connect<Profile>(Collection);
            var results = await collection.FindAsync(_ => true, cancellationToken: cancellationToken);
            return await results.ToListAsync(cancellationToken);
        }

        public async Task<Profile> GetOneAsync(ObjectId id, CancellationToken cancellationToken = default)
        {
            var collection = _connection.Connect<Profile>(Collection);
            var results = await collection.FindAsync(c => c.Id == id, cancellationToken: cancellationToken);
            return await results.FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Profile> UpdateAsync(Profile profile, CancellationToken cancellationToken = default)
        {
            var collection = _connection.Connect<Profile>(Collection);
            var filter = Builders<Profile>.Filter.Eq(nameof(profile.Id), profile.Id);
            _ = await collection.ReplaceOneAsync(filter, profile, cancellationToken: cancellationToken);
            return profile;
        }
    }
}
