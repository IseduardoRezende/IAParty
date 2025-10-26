using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Speech.Synthesis;

namespace IAParty.Domain.Entities
{
    public class Persona
    {
        public Persona()
        {
            Id = ObjectId.GenerateNewId();

            Name = string.Empty;
            Model = string.Empty;
            AvatarPath = string.Empty;
            Description = string.Empty;
        }

        [BsonId]
        public ObjectId Id { get; set; }

        public string Name { get; set; }

        public string AvatarPath { get; set; }

        public VoiceGender VoiceGender { get; set; }

        public string Description { get; set; } // "Um tutor de física com paciência e humor"

        public string Model { get; set; } // Ex: "llama3"        

        public decimal Temperature { get; set; } // Ex: "0.7"        
    }
}
