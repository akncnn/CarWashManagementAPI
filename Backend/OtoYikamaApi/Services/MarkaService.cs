using OtoYikamaApi.Models; // Modellerimizi kullanabilmek için
using Microsoft.Extensions.Options; // appsettings.json okumak için
using MongoDB.Driver; // MongoDB sürücüsünü kullanmak için

namespace OtoYikamaApi.Services
{
    // Bu sınıf, appsettings.json dosyasındaki "OtoYikamaDatabase" bölümünü
    // okuyup C# nesnesine çevirmek için kullanılacak.
    public class DatabaseSettings
    {
        public string ConnectionString { get; set; } = null!;
        public string DatabaseName { get; set; } = null!;
        public string MarkalarCollectionName { get; set; } = null!;
        public string UsersCollectionName { get; set; } = null!;
        public string CarsCollectionName { get; set; } = null!;
    }

    // --- MARKA İŞLEMLERİ İÇİN ANA SERVİS SINIFIMIZ ---
    public class MarkaService
    {
        private readonly IMongoCollection<Marka> _markalarCollection;
        private readonly IMongoCollection<Car> _carsCollection; // Silme işlemi için bu da gerekli

        // Bu "Constructor" (Yapıcı Metot), .NET'in "Dependency Injection" sistemi
        // sayesinde otomatik olarak çalıştırılacak ve bize ayar dosyasını (dbSettings) verecek.
        public MarkaService(IOptions<DatabaseSettings> dbSettings)
        {
            var settings = dbSettings.Value;
            var mongoClient = new MongoClient(settings.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(settings.DatabaseName);

            // Ayar dosyasındaki isimleri kullanarak MongoDB'deki collection'lara bağlanıyoruz.
            _markalarCollection = mongoDatabase.GetCollection<Marka>(settings.MarkalarCollectionName);
            _carsCollection = mongoDatabase.GetCollection<Car>(settings.CarsCollectionName);
        }

        // --- METOTLAR (Laravel Controller'daki mantığın karşılığı) ---

        // Karşılığı: Marka::all()
        public async Task<List<Marka>> GetAllAsync() =>
            await _markalarCollection.Find(_ => true).ToListAsync();

        // Karşılığı: Marka::findOrFail($id)
        public async Task<Marka?> GetByIdAsync(string id) =>
            await _markalarCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

        // Karşılığı: Marka::create([...])
        public async Task CreateAsync(Marka newMarka) =>
            await _markalarCollection.InsertOneAsync(newMarka);

        // Karşılığı: $M->update([...])
        public async Task UpdateAsync(string id, Marka updatedMarka) =>
            await _markalarCollection.ReplaceOneAsync(x => x.Id == id, updatedMarka);

        // Karşılığı: MarkaController::destroy($id) metodunun içindeki mantık
        public async Task<(bool, string)> DeleteAsync(string id)
        {
            // Laravel: if ($Mdel->cars->count() == 0)
            var relatedCarCount = await _carsCollection.CountDocumentsAsync(c => c.MarkaId == id);

            if (relatedCarCount > 0)
            {
                // Laravel: return view("markalar.error");
                return (false, "Bu markaya sahip araç kayıtları var! Silinemez.");
            }

            // Laravel: $Mdel->delete();
            await _markalarCollection.DeleteOneAsync(x => x.Id == id);
            return (true, "Başarıyla silindi.");
        }
    }
}