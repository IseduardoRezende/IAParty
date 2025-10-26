using IAParty.Domain.Entities;
using IAParty.Domain.Models;
using IAParty.Domain.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using System.Text;
using System.Threading.Channels;
using Whisper.net;

namespace IAParty.Domain.Services
{
    public class TranscriptionService : ITranscriptionService
    {
        const string Language = "pt";
        const string WhisperFileBin = @"C:\Models\Whisper\ggml-medium.bin";

        private readonly Channel<Request> _channel;
        private readonly IMemoryCache _memoryCache;

        public TranscriptionService(Channel<Request> channel, IMemoryCache memoryCache)
        {
            _channel = channel;
            _memoryCache = memoryCache;
        }

        public async Task RunAsync(string wavFile, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(wavFile);

            var factory = WhisperFactory.FromPath(WhisperFileBin);
            using var processor = factory.CreateBuilder().WithLanguage(Language).Build();

            var builder = new StringBuilder();

            await foreach (var segment in processor.ProcessAsync(File.OpenRead(wavFile), cancellationToken))
                builder.Append(segment.Text);

            var persona = _memoryCache.Get<Persona>(GetCurrentDataService.CurrentPersonaKey)!;

            var text = builder.ToString().Trim();
            var request = new Request { Text = text, Model = persona.Model, Temperature = (float)persona.Temperature };

            await _channel.Writer.WriteAsync(request, cancellationToken);
        }
    }
}
