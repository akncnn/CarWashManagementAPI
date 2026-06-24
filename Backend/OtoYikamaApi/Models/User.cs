using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace OtoYikamaApi.Models
{
    public class User
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        [BsonElement("name")]
        public string Name { get; set; } = null!;

        [BsonElement("email")]
        public string Email { get; set; } = null!;

        [BsonElement("password")]
        public string Password { get; set; } = null!;

        // Not: Laravel'deki 'remember_token', 'email_verified_at' gibi 
        // alanları API'mızda şimdilik kullanmayacağımız için eklemiyoruz.
        // İhtiyaç duyarsak daha sonra eklenebilirler.
    }
}