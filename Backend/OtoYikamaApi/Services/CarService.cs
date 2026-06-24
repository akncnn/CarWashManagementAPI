using OtoYikamaApi.Models; // Modellerimizi kullanabilmek için
using Microsoft.Extensions.Options; // appsettings.json okumak için
using MongoDB.Driver; // MongoDB sürücüsünü kullanmak için
using MongoDB.Bson.Serialization.Attributes; // [BsonElement] için

namespace OtoYikamaApi.Services
{
    public class CarService
    {
        // Collection'ları (tabloları) tanımlıyoruz
        private readonly IMongoCollection<Car> _carsCollection;
        private readonly IMongoCollection<Marka> _markalarCollection;
        private readonly IMongoCollection<User> _usersCollection;

        // Transaction (DB::beginTransaction) başlatabilmek için
        // MongoClient'ın kendisine ihtiyacımız var.
        private readonly IMongoClient _mongoClient;

        public CarService(IOptions<DatabaseSettings> dbSettings)
        {
            var settings = dbSettings.Value;
            _mongoClient = new MongoClient(settings.ConnectionString);
            var mongoDatabase = _mongoClient.GetDatabase(settings.DatabaseName);

            _carsCollection = mongoDatabase.GetCollection<Car>(settings.CarsCollectionName);
            _markalarCollection = mongoDatabase.GetCollection<Marka>(settings.MarkalarCollectionName);
            _usersCollection = mongoDatabase.GetCollection<User>(settings.UsersCollectionName);
        }

        // Karşılığı: Car::all() AMA ilişkilerle birlikte (JOIN)
        public async Task<List<CarWithDetails>> GetAllWithDetailsAsync()
        {
            // Bu, Laravel'deki "Car::with('marka', 'user')->get()" sorgusunun
            // MongoDB'deki karşılığıdır ($lookup = JOIN).

            // Lambda ifadelerinin C# derleyicisinin kafasını karıştırmasını önlemek için,
            // alan adlarını DOĞRUDAN string olarak veriyoruz.
            var aggregation = _carsCollection.Aggregate()

                // --- 1. JOIN (Marka) ---
                .Lookup<Marka, CarWithDetails>(
                    _markalarCollection.CollectionNamespace.CollectionName, // JOIN yapılacak koleksiyonun adı
                    "MarkaId",      // Car'daki alanın BSON adı (Foreign Key)
                    "_id",          // Marka'daki alanın BSON adı (Primary Key)
                    "MarkaDetails"  // Sonucun atanacağı alanın adı
                )

                // --- 2. JOIN (User) ---
                .Lookup<User, CarWithDetails>(
                    _usersCollection.CollectionNamespace.CollectionName, // JOIN yapılacak koleksiyonun adı
                    "UserId",       // Car'daki alanın BSON adı (Foreign Key)
                    "_id",          // User'daki alanın BSON adı (Primary Key)
                    "UserDetails"   // Sonucun atanacağı alanın adı
                )

                // $lookup sonucu dizi (array) döner, biz teke indiriyoruz
                .Unwind<CarWithDetails, CarWithDetails>(cw => cw.MarkaDetails, new AggregateUnwindOptions<CarWithDetails> { PreserveNullAndEmptyArrays = true })
                .Unwind<CarWithDetails, CarWithDetails>(cw => cw.UserDetails, new AggregateUnwindOptions<CarWithDetails> { PreserveNullAndEmptyArrays = true });

            return await aggregation.ToListAsync();
        }

        // Karşılığı: Car::findOrFail($id)
        public async Task<Car?> GetByIdAsync(string id) =>
            await _carsCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

        // Karşılığı: Car::where('durum', 'yikanmadi')->count()
        public async Task<long> GetPendingCarCountAsync() =>
            await _carsCollection.CountDocumentsAsync(c => c.Durum == "yikanmadi");

        // Karşılığı: CarController@store içindeki tüm mantık (Transaction dahil)
        public async Task<Car> CreateCarAndUserAsync(Car newCar, User? newUser)
        {
            // Laravel: DB::beginTransaction();
            using (var session = await _mongoClient.StartSessionAsync())
            {
                // Transaction'ı başlat
                session.StartTransaction();
                try
                {
                    // Eğer yeni bir kullanıcı oluşturulması gerekiyorsa
                    // Laravel: if (!request()->input("user_id")) { ... }
                    if (newUser != null)
                    {
                        // Laravel: $kullanici = User::create([...]);
                        await _usersCollection.InsertOneAsync(session, newUser);
                        // Laravel: "user_id" => $kullanici->id
                        newCar.UserId = newUser.Id!; // Oluşan ID'yi arabaya ata
                    }

                    // Laravel: Car::create([...]);
                    await _carsCollection.InsertOneAsync(session, newCar);

                    // Her şey başarılıysa, işlemi onayla
                    // Laravel: DB::commit();
                    await session.CommitTransactionAsync();
                    return newCar;
                }
                catch (Exception)
                {
                    // Hata olursa, tüm işlemleri geri al
                    // Laravel: DB::rollBack();
                    await session.AbortTransactionAsync();
                    throw; // Hatayı üst katmana (Controller'a) fırlat
                }
            }
        }

        // Karşılığı: $araba->update([...])
        public async Task UpdateAsync(string id, Car updatedCar) =>
            await _carsCollection.ReplaceOneAsync(x => x.Id == id, updatedCar);

        // Karşılığı: CarController@durum($id)
        public async Task UpdateDurumAsync(Car carToUpdate)
        {
            // Laravel: "durum" => $araba->durum == 'yikanmadi' ? "yikandi" : 'yikanmadi'
            var newStatus = carToUpdate.Durum == "yikanmadi" ? "yikandi" : "yikanmadi";

            var updateDefinition = Builders<Car>.Update.Set(c => c.Durum, newStatus);

            await _carsCollection.UpdateOneAsync(c => c.Id == carToUpdate.Id, updateDefinition);
        }
    }

    // `GetAllWithDetailsAsync` metodumuzun (Aggregation) sonucunu
    // C#'ta düzgün bir şekilde yakalayabilmek için yardımcı bir sınıfa ihtiyacımız var.
    public class CarWithDetails : Car
    {
        // Laravel'deki $A->marka ilişkisinin karşılığı
        // $lookup bir dizi (array) döndürür, bu yüzden tip List olmalı
        [BsonElement("MarkaDetails")]
        public Marka MarkaDetails { get; set; } = null!;

        // Laravel'deki $A->user ilişkisinin karşılığı
        // $lookup bir dizi (array) döndürür, bu yüzden tip List olmalı
        [BsonElement("UserDetails")]
        public User UserDetails { get; set; } = null!;
    }
}