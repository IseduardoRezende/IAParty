using IAParty.Domain.Entities;
using IAParty.Domain.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;

namespace IAParty.Domain.Services
{
    public class GetCurrentDataService : IGetCurrentDataService
    {
        private readonly IMemoryCache _memoryCache;

        public const string CurrentPersonaKey = "persona";
        public const string CurrentProfileKey = "profile";

        public GetCurrentDataService(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        public Persona SetCurrentPersona(Persona persona, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(persona);

            _memoryCache.Set(CurrentPersonaKey, persona);
            return persona;
        }

        public Profile SetCurrentProfile(Profile profile, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(profile);

            _memoryCache.Set(CurrentProfileKey, profile);
            return profile;
        }
    }
}
