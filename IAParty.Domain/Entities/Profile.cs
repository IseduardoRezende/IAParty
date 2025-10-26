using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IAParty.Domain.Entities
{
    public class Profile
    {
        public Profile()
        {
            Id = ObjectId.GenerateNewId();
            Name = string.Empty;
            Bio = string.Empty;
        }

        [BsonId]
        public ObjectId Id { get; set; }

        public string Name { get; set; }

        public string Bio { get; set; }
    }
}
