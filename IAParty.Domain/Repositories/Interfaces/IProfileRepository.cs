using IAParty.Domain.Entities;
using MongoDB.Bson;

namespace IAParty.Domain.Repositories.Interfaces
{
    public interface IProfileRepository
    {
        Task<IEnumerable<Profile>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<Profile> GetOneAsync(ObjectId id, CancellationToken cancellationToken = default);

        Task<Profile> CreateAsync(Profile profile, CancellationToken cancellationToken = default);

        Task<Profile> UpdateAsync(Profile profile, CancellationToken cancellationToken = default);

        Task<bool> DeleteAsync(ObjectId id, CancellationToken cancellationToken = default);
    }
}
