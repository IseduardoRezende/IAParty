using IAParty.Domain.Entities;
using IAParty.Domain.Models;
using IAParty.Domain.Services.Interfaces;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System.Text;

namespace IAParty.Domain.Services
{
    public class IAService : IIAService
    {
        private readonly ILogger<IAService> _logger;
        private readonly IChatClient _chatClient;
        private readonly IMemoryCache _memoryCache;
        private readonly IContextService _contextService;
        private readonly IConversationMessageService _conversationMessageService;

        const string DefaultInstructions = "Apenas retorne texto sem simbolos e sinais";

        public IAService(
            IChatClient chatClient,
            ILogger<IAService> logger,
            IMemoryCache memoryCache,
            IContextService contextService,
            IConversationMessageService conversationMessageService)
        {
            _logger = logger;
            _chatClient = chatClient;
            _memoryCache = memoryCache;
            _contextService = contextService;
            _conversationMessageService = conversationMessageService;
        }

        public async Task<Response> SendAsync(Request request, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(request);

            _logger.LogInformation("[User] Content input: {Text}", request.Text);

            var persona = _memoryCache.Get<Persona>(GetCurrentDataService.CurrentPersonaKey)!;
            var profile = _memoryCache.Get<Profile>(GetCurrentDataService.CurrentProfileKey)!;

            await CreateConversationMessageAsync(request, persona, profile, cancellationToken);

            var builder = new StringBuilder();

            var chatOptions = new ChatOptions
            {
                ModelId = request.Model,
                Temperature = request.Temperature,
                Instructions = DefaultInstructions,
            };

            await foreach (var item in _chatClient
                .GetStreamingResponseAsync(_contextService.GetFullContext(persona.Id, profile.Id), chatOptions, cancellationToken))
            {
                builder.Append(item.Text);
            }

            var content = builder.ToString();

            _logger.LogInformation("[Assistant] Content output: {Content}", content);

            return new Response { Content = content };
        }

        private async Task CreateConversationMessageAsync(
            Request request,
            Persona persona,
            Profile profile,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(request);
            ArgumentNullException.ThrowIfNull(persona);
            ArgumentNullException.ThrowIfNull(profile);

            await _conversationMessageService.AddAsync(new ConversationMessage
            {
                PersonaId = persona.Id,
                ProfileId = profile.Id,
                Text = request.Text,
                Role = Role.User
            }, cancellationToken);

            _contextService.AddMemory(new ChatMessage(Request.Role, request.Text));
        }
    }
}
