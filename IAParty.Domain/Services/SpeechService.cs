using IAParty.Domain.Entities;
using IAParty.Domain.Models;
using IAParty.Domain.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using System.Globalization;
using System.Speech.Synthesis;

namespace IAParty.Domain.Services
{
    public class SpeechService : ISpeechService
    {
        const string Language = "pt-BR";

#pragma warning disable CA1416 // Validar a compatibilidade da plataforma
        private readonly SpeechSynthesizer _speech = new();
#pragma warning restore CA1416 // Validar a compatibilidade da plataforma

        private readonly CultureInfo _cultureInfo = new(Language);
        private readonly IMemoryCache _memoryCache;
        private readonly ISystemStatus _systemStatus;

        public SpeechService(ISystemStatus systemStatus, IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
            _systemStatus = systemStatus;
        }

        private void Dispose()
        {
#pragma warning disable CA1416 // Validar a compatibilidade da plataforma
            _speech.Dispose();
#pragma warning restore CA1416 // Validar a compatibilidade da plataforma
        }

        public async Task SpeakAsync(Response response, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(response);

            var persona = _memoryCache.Get<Persona>(GetCurrentDataService.CurrentPersonaKey)!;
            _systemStatus.SetStatus(StatusType.IAAnswering);

#pragma warning disable CA1416 // Validar a compatibilidade da plataforma
            _speech.SelectVoiceByHints(persona.VoiceGender, VoiceAge.Child);

            await Task.Run(() =>
            {
                _speech.Speak(InitializePromptBuilder(response));

                Dispose();
                _systemStatus.SetStatus(StatusType.IAReady);
            }, cancellationToken);

#pragma warning restore CA1416 // Validar a compatibilidade da plataforma

        }

        public async Task StopAsync(CancellationToken cancellationToken = default)
        {
#pragma warning disable CA1416 // Validar a compatibilidade da plataforma

            await Task.Run(() =>
            {
                Dispose();

                _speech.Pause();
                _speech.SpeakAsyncCancelAll();
                _speech.Resume();

                Dispose();
                _systemStatus.SetStatus(StatusType.IAReady);
            }, cancellationToken);
#pragma warning restore CA1416 // Validar a compatibilidade da plataforma

        }

        private PromptBuilder InitializePromptBuilder(Response response)
        {
            ArgumentNullException.ThrowIfNull(response);

#pragma warning disable CA1416 // Validar a compatibilidade da plataforma
            var builder = new PromptBuilder(_cultureInfo);
            builder.AppendText(response.Content);
#pragma warning restore CA1416 // Validar a compatibilidade da plataforma

            return builder;
        }
    }
}
