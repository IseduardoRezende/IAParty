using IAParty.Domain.Entities;
using Microsoft.Extensions.AI;

namespace IAParty.Domain.Utils
{
    public static class ChatUtils
    {
        public static ChatMessage ToChatMessage(this ConversationMessage conversation)
        {
            ArgumentNullException.ThrowIfNull(conversation);
            return new ChatMessage(conversation.Role.ToChatRole(), conversation.Text);
        }
    }
}
