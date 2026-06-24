using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace OtoYikamaApi.Models
{
    public class Car
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        // Laravel: $table->unsignedBigInteger("user_id");
        // Laravel: public function user(){ return $this->belongsTo(User::class,"user_id"); }
        // MongoDB'de "join" olmadığı için sadece User'ın Id'sini string olarak tutuyoruz.
        [BsonRepresentation(BsonType.ObjectId)]
        public string? UserId { get; set; } = null!;

        // Laravel: $table->unsignedBigInteger("marka_id");
        // Laravel: public function marka(){ return $this->belongsTo(Marka::class,"marka_id"); }
        [BsonRepresentation(BsonType.ObjectId)]
        public string? MarkaId { get; set; } = null!;

        // Laravel: $table->string("plaka");
        [BsonElement("plaka")]
        public string Plaka { get; set; } = null!;

        // Laravel: $table->string("model");
        [BsonElement("model")]
        public string Model { get; set; } = null!;

        // Laravel: $table->string("renk");
        [BsonElement("renk")]
        public string Renk { get; set; } = null!;

        // Laravel: $table->string("tip");
        [BsonElement("tip")]
        public string Tip { get; set; } = null!;

        // Laravel: $table->integer("sira");
        [BsonElement("sira")]
        public int Sira { get; set; }

        // Laravel: $table->string("durum");
        [BsonElement("durum")]
        public string Durum { get; set; } = "yikanmadi"; // Varsayılan değer

        // Laravel: $table->double("fiyat");
        [BsonElement("fiyat")]
        public double Fiyat { get; set; }

        // Laravel: $table->enum("kapsam",["ic","dis","ic_dis"]);
        // Enum'ları string olarak tutmak en basit yoldur.
        [BsonElement("kapsam")]
        public string Kapsam { get; set; } = null!;

        // Laravel: $table->timestamps();
        // MongoDB'de bu otomatik değildir. Elle ekleyebiliriz.
        [BsonElement("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}