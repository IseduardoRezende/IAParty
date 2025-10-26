using IAParty.Domain.Entities;
using IAParty.Domain.Repositories.Interfaces;
using IAParty.Domain.Services.Interfaces;
using Microsoft.Extensions.AI;
using MongoDB.Bson;

namespace IAParty.Domain.Services
{
    public class ProfileService : IProfileService
    {
        private readonly IContextService _contextService;
        private readonly IProfileRepository _profileRepository;
        private readonly IConversationMessageService _conversationMessageService;

        public ProfileService(
            IContextService contextService,
            IProfileRepository profileRepository,
            IConversationMessageService conversationMessageService)
        {
            _contextService = contextService;
            _profileRepository = profileRepository;
            _conversationMessageService = conversationMessageService;
        }

        public async Task<Profile> CreateAsync(Profile profile, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(profile);

            profile = await _profileRepository.CreateAsync(profile, cancellationToken);

            await SetConversationMessageAsync(profile, cancellationToken);

            return profile;
        }

        public async Task<bool> DeleteAsync(ObjectId id, CancellationToken cancellationToken = default)
        {
            return await _profileRepository.DeleteAsync(id, cancellationToken);
        }

        public async Task<IEnumerable<Profile>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _profileRepository.GetAllAsync(cancellationToken);
        }

        public async Task<Profile> GetOneAsync(ObjectId id, CancellationToken cancellationToken = default)
        {
            return await _profileRepository.GetOneAsync(id, cancellationToken);
        }

        public async Task<Profile> UpdateAsync(Profile profile, CancellationToken cancellationToken = default)
        {
            return await _profileRepository.UpdateAsync(profile, cancellationToken);
        }

        private async Task SetConversationMessageAsync(Profile profile, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(profile);

            await _conversationMessageService.AddAsync(new ConversationMessage
            {
                Role = Role.User,
                Text = profile.Bio,
                ProfileId = profile.Id,
                IsInitialContext = true,
                PersonaId = ObjectId.Empty,
            }, cancellationToken);

            _contextService.SetProfileMemory(profile.Id, new ChatMessage(ChatRole.User, profile.Bio));
        }
    }
}
