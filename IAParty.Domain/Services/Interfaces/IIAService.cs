using IAParty.Domain.Models;

namespace IAParty.Domain.Services.Interfaces
{
    public interface IIAService
    {
        Task<Response> SendAsync(Request input, CancellationToken cancellationToken);
    }
}
