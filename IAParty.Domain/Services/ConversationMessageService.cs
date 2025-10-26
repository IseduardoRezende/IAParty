using IAParty.Domain.Entities;
using IAParty.Domain.Repositories.Interfaces;
using IAParty.Domain.Services.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Bson;

namespace IAParty.Domain.Services
{
    public class ConversationMessageService : IConversationMessageService
    {
        private readonly IMemoryCache _memoryCache;
        private readonly MemoryCacheEntryOptions _cacheEntryOptions = new()
        {
            Priority = CacheItemPriority.High,
        };

        private readonly IConversationMessageRepository _conversationMessageRepository;

        public ConversationMessageService(
            IMemoryCache memoryCache,
            IConversationMessageRepository conversationMessageRepository)
        {
            _memoryCache = memoryCache;
            _conversationMessageRepository = conversationMessageRepository;
        }

        public async Task<IEnumerable<ConversationMessage>> GetAsync(
            ObjectId personaId,
            ObjectId profileId,
            CancellationToken cancellationToken = default)
        {
            string key = GetKey(personaId, profileId);

            if (_memoryCache.TryGetValue<IEnumerable<ConversationMessage>>(key, out var conversations))
                return conversations!;

            var contextConversations = await _conversationMessageRepository
                .GetAsync(c => (c.PersonaId == personaId || c.ProfileId == profileId) && c.IsInitialContext,
                        cancellationToken);

            conversations = await _conversationMessageRepository
                .GetAsync(c => c.PersonaId == personaId && c.ProfileId == profileId,
                         cancellationToken);

            conversations = [.. contextConversations, .. conversations];

            if (conversations is null || !conversations.Any())
                return [];

            _memoryCache.Set(key, conversations);
            return conversations;
        }

        public async Task AddAsync(ConversationMessage conversation, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(conversation);

            var conversations = await GetAsync(conversation.PersonaId, conversation.ProfileId, cancellationToken);
            conversations = [.. conversations, conversation];

            var key = GetKey(conversation.PersonaId, conversation.ProfileId);
            _memoryCache.Set(key, conversations, _cacheEntryOptions);

            await _conversationMessageRepository.CreateAsync(conversation, cancellationToken);
        }

        private static string GetKey(ObjectId personaId, ObjectId profileId)
        {
            return $"{personaId}:{profileId}";
        }
    }
}
