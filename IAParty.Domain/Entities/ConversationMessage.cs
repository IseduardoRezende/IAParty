using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IAParty.Domain.Entities
{
    public class ConversationMessage
    {
        public ConversationMessage()
        {
            Id = ObjectId.GenerateNewId();
            Text = string.Empty;
            Timestamp = DateTime.UtcNow;
        }

        [BsonId]
        public ObjectId Id { get; set; }

        public ObjectId PersonaId { get; set; }

        public ObjectId ProfileId { get; set; }

        public bool IsInitialContext { get; set; }

        public Role Role { get; set; }

        public string Text { get; set; }

        public DateTime Timestamp { get; set; }
    }

    public enum Role : byte
    {
        User,
        Assistant,
        System
    }
}
