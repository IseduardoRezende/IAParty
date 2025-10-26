namespace IAParty.Domain.Services.Interfaces
{
    public interface IAudioService
    {        
        Task StartRecordingAsync(CancellationToken cancellationToken = default);

        Task StopRecordingAsync(CancellationToken cancellationToken = default);
    }
}
