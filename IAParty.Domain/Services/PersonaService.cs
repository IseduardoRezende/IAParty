using IAParty.Domain.Entities;
using IAParty.Domain.Repositories.Interfaces;
using IAParty.Domain.Services.Interfaces;
using Microsoft.Extensions.AI;
using MongoDB.Bson;

namespace IAParty.Domain.Services
{
    public class PersonaService : IPersonaService
    {
        private readonly IContextService _contextService;
        private readonly IPersonaRepository _personaRepository;
        private readonly IConversationMessageService _conversationMessageService;

        public PersonaService(
            IContextService contextService,
            IPersonaRepository personaRepository,
            IConversationMessageService conversationMessageService)
        {
            _contextService = contextService;
            _personaRepository = personaRepository;
            _conversationMessageService = conversationMessageService;
        }

        public async Task<Persona> CreateAsync(Persona persona, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(persona);

            persona = await _personaRepository.CreateAsync(persona, cancellationToken);

            await SetConversationMessageAsync(persona, cancellationToken);

            return persona;
        }

        public async Task<bool> DeleteAsync(ObjectId id, CancellationToken cancellationToken = default)
        {
            return await _personaRepository.DeleteAsync(id, cancellationToken);
        }

        public async Task<IEnumerable<Persona>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _personaRepository.GetAllAsync(cancellationToken);
        }

        public async Task<Persona> GetOneAsync(ObjectId id, CancellationToken cancellationToken = default)
        {
            return await _personaRepository.GetOneAsync(id, cancellationToken);
        }

        public async Task<Persona> UpdateAsync(Persona persona, CancellationToken cancellationToken = default)
        {
            return await _personaRepository.UpdateAsync(persona, cancellationToken);
        }

        //TODO: AddOrUpdate for Profile and Persona Conversation Message
        //TODO: Update & Delete for Profile and Persona UI

        private async Task SetConversationMessageAsync(Persona persona, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(persona);

            await _conversationMessageService.AddAsync(new ConversationMessage
            {
                Role = Role.System,
                PersonaId = persona.Id,
                IsInitialContext = true,
                ProfileId = ObjectId.Empty,
                Text = persona.Description,
            }, cancellationToken);

            _contextService.SetPersonaMemory(persona.Id, new ChatMessage(ChatRole.System, persona.Description));
        }
    }
}
