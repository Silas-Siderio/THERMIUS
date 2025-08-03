
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Thermius_Backend.Models
{
    public class Device
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        [BsonElement("name")]
        public string Name { get; set; }

        [BsonElement("location")]
        public string Location { get; set; }

        [BsonElement("status")]
        public string Status { get; set; }
    }
}
