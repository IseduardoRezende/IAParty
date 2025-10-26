using IAParty.Domain.Models;
using IAParty.Domain.Services.Interfaces;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Threading.Channels;

namespace IAParty.Domain.Workers
{
    public class ResponseWorker : BackgroundService
    {
        private readonly Channel<Response> _channel;
        private readonly IServiceProvider _serviceProvider;

        public ResponseWorker(
            Channel<Response> channel,
            IServiceProvider serviceProvider)
        {
            _channel = channel;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await foreach (var response in _channel.Reader.ReadAllAsync(stoppingToken).ConfigureAwait(false))
            {
                using var scope = _serviceProvider.CreateScope();
                var speechService = scope.ServiceProvider.GetRequiredService<ISpeechService>();

                await Task.Run(async () => await speechService.SpeakAsync(response, stoppingToken), stoppingToken);
            }
        }
    }
}
