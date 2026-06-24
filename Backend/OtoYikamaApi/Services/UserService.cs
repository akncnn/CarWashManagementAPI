using OtoYikamaApi.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace OtoYikamaApi.Services
{
    public class UserService
    {
        private readonly IMongoCollection<User> _usersCollection;

        public UserService(IOptions<DatabaseSettings> dbSettings)
        {
            var settings = dbSettings.Value;
            var mongoClient = new MongoClient(settings.ConnectionString);
            var mongoDatabase = mongoClient.GetDatabase(settings.DatabaseName);

            // appsettings.json'daki "UsersCollectionName" ayarını kullanıyoruz
            _usersCollection = mongoDatabase.GetCollection<User>(settings.UsersCollectionName);
        }

        // Karşılığı: User::all()
        public async Task<List<User>> GetAllAsync() =>
            await _usersCollection.Find(_ => true).ToListAsync();

        // Karşılığı: User::findOrFail($id) (İhtiyacımız olacak)
        public async Task<User?> GetByIdAsync(string id) =>
            await _usersCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

        // Karşılığı: User::create([...])
        public async Task CreateAsync(User newUser) =>
            await _usersCollection.InsertOneAsync(newUser);

        // (Şimdilik User için Update ve Delete eklemiyoruz,
        //  sadece CarController'ın ihtiyaçlarını karşılıyoruz)
    }
}