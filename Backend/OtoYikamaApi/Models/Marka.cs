using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace OtoYikamaApi.Models
{
    public class Marka
    {
        [BsonId] // Bu, alanın MongoDB'de Primary Key (_id) olduğunu belirtir.
        [BsonRepresentation(BsonType.ObjectId)] // Tipi ObjectId'dir, C#'ta string olarak tutarız.
        public string? Id { get; set; }

        [BsonElement("isim")] // MongoDB'deki alan adının "isim" olacağını belirtir.
        public string Isim { get; set; } = null!;
    }
}