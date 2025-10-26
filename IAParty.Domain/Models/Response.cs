using Microsoft.Extensions.AI;

namespace IAParty.Domain.Models
{
    public class Response
    {
        public Response()
        {
            Content = string.Empty;
        }

        public string Content { get; set; }

        public static ChatRole Role => ChatRole.Assistant;
    }
}
