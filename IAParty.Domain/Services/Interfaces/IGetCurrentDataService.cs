using IAParty.Domain.Entities;

namespace IAParty.Domain.Services.Interfaces
{
    public interface IGetCurrentDataService
    {
        Persona SetCurrentPersona(Persona persona, CancellationToken cancellationToken = default);
     
        Profile SetCurrentProfile(Profile profile, CancellationToken cancellationToken = default);
    }
}
