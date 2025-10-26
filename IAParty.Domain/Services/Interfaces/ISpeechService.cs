using IAParty.Domain.Models;

namespace IAParty.Domain.Services.Interfaces
{
    public interface ISpeechService
    {
        Task SpeakAsync(Response response, CancellationToken cancellationToken = default);
        
        Task StopAsync(CancellationToken cancellationToken = default);
    }
}