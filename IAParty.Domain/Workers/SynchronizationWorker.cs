using IAParty.Domain.Entities;
using IAParty.Domain.Models;
using IAParty.Domain.Repositories.Interfaces;
using IAParty.Domain.Services.Interfaces;
using IAParty.Domain.Utils;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MongoDB.Bson;
using System.Threading.Channels;

namespace IAParty.Domain.Workers
{
    public class SynchronizationWorker : BackgroundService
    {
        private readonly IContextService _contextService;
        private readonly IServiceProvider _serviceProvider;
        private readonly Channel<Synchronization> _channel;

        public SynchronizationWorker(
            IServiceProvider serviceProvider,
            Channel<Synchronization> channel,
            IContextService contextService)
        {
            _channel = channel;
            _serviceProvider = serviceProvider;
            _contextService = contextService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken = default)
        {
            await foreach (var sync in _channel.Reader.ReadAllAsync(stoppingToken).ConfigureAwait(false))
            {
                if (!sync.Start)
                    return;

                var chatMessages = _contextService.GetContext();

                if (chatMessages is null || chatMessages.Count > 0)
                    return;

                using var scope = _serviceProvider.CreateScope();
                var conversationMessageRepository = scope.ServiceProvider.GetRequiredService<IConversationMessageRepository>();

                var conversations = await conversationMessageRepository.GetAllAsync(stoppingToken);

                if (conversations is null || !conversations.Any())
                    return;

                ReloadPersonaMessage(conversations);
                ReloadProfileMessage(conversations);
                ReloadChatMessages(conversations);
            }
        }

        private void ReloadChatMessages(IEnumerable<ConversationMessage> conversationMessages)
        {
            if (conversationMessages is null || !conversationMessages.Any())
                return;

            List<ChatMessage> chatMessages = [];

            foreach (var conversation in conversationMessages.Where(c => !c.IsInitialContext))
            {
                chatMessages.Add(new ChatMessage(conversation.Role.ToChatRole(), conversation.Text));
            }

            _contextService.AddMemories(chatMessages); //TODO Usar Dicionario
        }

        private void ReloadPersonaMessage(IEnumerable<ConversationMessage> conversationMessages)
        {
            if (conversationMessages is null || !conversationMessages.Any())
                return;

            var conversations = conversationMessages.Where(c => c.IsInitialContext && c.PersonaId != ObjectId.Empty);

            foreach (var conversation in conversations)
            {
                _contextService.SetPersonaMemory(conversation.PersonaId, conversation.ToChatMessage());
            }
        }

        private void ReloadProfileMessage(IEnumerable<ConversationMessage> conversationMessages)
        {
            if (conversationMessages is null || !conversationMessages.Any())
                return;

            var conversations = conversationMessages.Where(c => c.IsInitialContext && c.ProfileId != ObjectId.Empty);

            foreach (var conversation in conversations)
            {
                _contextService.SetProfileMemory(conversation.ProfileId, conversation.ToChatMessage());
            }
        }
    }
}
