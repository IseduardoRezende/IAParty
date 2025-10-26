using Microsoft.Extensions.AI;

namespace IAParty.Domain.Models
{
    public class Request
    {
        public Request()
        {
            Text = string.Empty;
            Model = string.Empty;
        }

        public string Model { get; set; }

        public float Temperature { get; set; }

        public string Text { get; set; }      

        public static ChatRole Role => ChatRole.User;
    }
}
