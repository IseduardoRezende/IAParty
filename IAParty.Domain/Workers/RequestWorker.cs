using IAParty.Domain.Entities;
using IAParty.Domain.Models;
using IAParty.Domain.Services;
using IAParty.Domain.Services.Interfaces;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Threading.Channels;

namespace IAParty.Domain.Workers
{
    public class RequestWorker : BackgroundService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly IContextService _contextService;
        private readonly Channel<Request> _requestChannel;
        private readonly Channel<Response> _responseChannel;
        private readonly IServiceProvider _serviceProvider;

        public RequestWorker(
            IContextService contextService,
            Channel<Request> requestChannel,
            Channel<Response> responseChannel,
            IServiceProvider serviceProvider,
            IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
            _contextService = contextService;
            _requestChannel = requestChannel;
            _responseChannel = responseChannel;
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await foreach (var input in _requestChannel.Reader.ReadAllAsync(stoppingToken).ConfigureAwait(false))
            {
                using var scope = _serviceProvider.CreateScope();
                var iaService = scope.ServiceProvider.GetRequiredService<IIAService>();

                var response = await iaService.SendAsync(input, stoppingToken);

                await CreateConversationMessageAsync(response, stoppingToken);

                await _responseChannel.Writer.WriteAsync(response, stoppingToken);
            }
        }

        private async Task CreateConversationMessageAsync(Response response, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(response);

            var persona = _memoryCache.Get<Persona>(GetCurrentDataService.CurrentPersonaKey)!;
            var profile = _memoryCache.Get<Profile>(GetCurrentDataService.CurrentProfileKey)!;

            using var scope = _serviceProvider.CreateScope();
            var conversationMessageService = scope.ServiceProvider.GetRequiredService<IConversationMessageService>();

            var content = response.Content.Trim();

            await conversationMessageService.AddAsync(new ConversationMessage
            {
                PersonaId = persona.Id,
                ProfileId = profile.Id,
                Text = content,
                Role = Role.Assistant
            }, cancellationToken);

            _contextService.AddMemory(new ChatMessage(Response.Role, content));
        }
    }
}
