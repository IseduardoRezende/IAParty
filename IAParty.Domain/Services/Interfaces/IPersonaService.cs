using IAParty.Domain.Entities;
using MongoDB.Bson;

namespace IAParty.Domain.Services.Interfaces
{
    public interface IPersonaService
    {
        Task<Persona> CreateAsync(Persona persona, CancellationToken cancellationToken = default);

        Task<Persona> UpdateAsync(Persona persona, CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(ObjectId id, CancellationToken cancellationToken = default);

        Task<Persona> GetOneAsync(ObjectId id, CancellationToken cancellationToken = default);

        Task<IEnumerable<Persona>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}
