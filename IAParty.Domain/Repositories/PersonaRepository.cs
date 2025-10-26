using IAParty.Domain.Entities;
using IAParty.Domain.Repositories.Interfaces;
using IAParty.Domain.Settings;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace IAParty.Domain.Repositories
{
    public class PersonaRepository(IOptions<MongoConnection> options) : IPersonaRepository
    {
        private readonly MongoConnection _connection = options.Value;

        const string Collection = nameof(Persona);
        
        public async Task<Persona> CreateAsync(Persona persona, CancellationToken cancellationToken = default)
        {
            var collection = _connection.Connect<Persona>(Collection);
            await collection.InsertOneAsync(persona, cancellationToken: cancellationToken);
            return persona;
        }

        public async Task<bool> DeleteAsync(ObjectId id, CancellationToken cancellationToken = default)
        {
            var collection = _connection.Connect<Persona>(Collection);
            var result = await collection.DeleteOneAsync(c => c.Id == id, cancellationToken);
            return result.DeletedCount > 0;
        }

        public async Task<IEnumerable<Persona>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var collection = _connection.Connect<Persona>(Collection);
            var results = await collection.FindAsync(_ => true, cancellationToken: cancellationToken);
            return await results.ToListAsync(cancellationToken);
        }

        public async Task<Persona> GetOneAsync(ObjectId id, CancellationToken cancellationToken = default)
        {
            var collection = _connection.Connect<Persona>(Collection);
            var results = await collection.FindAsync(c => c.Id == id, cancellationToken: cancellationToken);
            return await results.FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<Persona> UpdateAsync(Persona persona, CancellationToken cancellationToken = default)
        {
            var collection = _connection.Connect<Persona>(Collection);
            var filter = Builders<Persona>.Filter.Eq(nameof(persona.Id), persona.Id);
            _ = await collection.ReplaceOneAsync(filter, persona, cancellationToken: cancellationToken);
            return persona;
        }
    }
}
