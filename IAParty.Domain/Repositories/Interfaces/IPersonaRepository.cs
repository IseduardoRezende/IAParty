using IAParty.Domain.Entities;
using MongoDB.Bson;

namespace IAParty.Domain.Repositories.Interfaces
{
    public interface IPersonaRepository
    {
        Task<IEnumerable<Persona>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<Persona> GetOneAsync(ObjectId id, CancellationToken cancellationToken = default);

        Task<Persona> CreateAsync(Persona persona, CancellationToken cancellationToken = default);

        Task<Persona> UpdateAsync(Persona persona, CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(ObjectId id, CancellationToken cancellationToken = default);
    }
}
