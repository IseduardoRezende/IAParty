using IAParty.Domain.Entities;
using Microsoft.Extensions.AI;

namespace IAParty.Domain.Utils
{
    public static class RoleUtils
    {

        public static ChatRole ToChatRole(this Role role)
        {
            return role switch
            {
                Role.User => ChatRole.User,
                Role.System => ChatRole.System,
                Role.Assistant => ChatRole.Assistant,
                _ => throw new ArgumentException("Invalid Type.")
            };
        }
    }
}
