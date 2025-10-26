using IAParty.Domain.Models;
using IAParty.Domain.Services.Interfaces;
using IAParty.Domain.Utils;
using NAudio.Wave;

namespace IAParty.Domain.Services
{
    public class AudioService : IAudioService
    {
        private string _fileName;
        private WaveInEvent? _waveIn;
        private WaveFileWriter? _writer;
        private readonly ISystemStatus _systemStatus;

        const int Rate = 16_000;
        const int Bits = 16;
        const int Channel = 1;

        private readonly ITranscriptionService _transcriptionService;

        public AudioService(ITranscriptionService transcriptionService, ISystemStatus systemStatus)
        {
            _transcriptionService = transcriptionService;
            _systemStatus = systemStatus;

            _fileName = string.Empty;
        }

        public async Task StartRecordingAsync(CancellationToken cancellationToken = default)
        {
            _fileName = AudioFileUtils.CreateFilePath();
            ArgumentException.ThrowIfNullOrWhiteSpace(_fileName);

            // Initialize WaveInEvent for microphone input
            _waveIn = new WaveInEvent
            {
                WaveFormat = new WaveFormat(Rate, Bits, Channel) // Sample rate, bits per sample, channels (mono)
            };

            // Create a WaveFileWriter to save the audio
            _writer = new WaveFileWriter(_fileName, _waveIn.WaveFormat);

            // Subscribe to the DataAvailable event
            _waveIn.DataAvailable += Write!;

            _systemStatus.SetStatus(StatusType.IAListening);

            // Start recording
            await Task.Run(() => _waveIn.StartRecording(), cancellationToken);
        }

        private void Write(object sender, WaveInEventArgs e)
        {
            // Write the captured audio data to the file
            _writer?.Write(e.Buffer, 0, e.BytesRecorded);
        }

        public async Task StopRecordingAsync(CancellationToken cancellationToken = default)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(_fileName);

            // Stop recording
            if (_waveIn is not null)
            {
                _waveIn.StopRecording();
                _waveIn.Dispose();
                _waveIn = null;
            }

            // Close and dispose the WaveFileWriter
            if (_writer is not null)
            {
                _writer.Dispose();
                _writer = null;
            }

            _systemStatus.SetStatus(StatusType.IAThinking);
            await Task.Run(async () => await _transcriptionService.RunAsync(_fileName, cancellationToken), cancellationToken);
        }
    }
}
