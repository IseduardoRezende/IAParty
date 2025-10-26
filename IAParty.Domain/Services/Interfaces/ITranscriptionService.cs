
namespace IAParty.Domain.Services.Interfaces
{
    public interface ITranscriptionService
    {
        Task RunAsync(string wavFile, CancellationToken cancellationToken = default);
    }
}
