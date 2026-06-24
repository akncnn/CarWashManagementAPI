using Microsoft.AspNetCore.Mvc;
using OtoYikamaApi.Models;
using OtoYikamaApi.Services;

namespace OtoYikamaApi.Controllers
{
    [ApiController]
    [Route("api/arabalar")] // Laravel: Route::prefix('/arabalar')
    public class CarController : ControllerBase
    {
        // Gerekli tüm servisleri "Dependency Injection" ile içeri alıyoruz
        private readonly CarService _carService;
        private readonly UserService _userService;
        private readonly MarkaService _markaService;

        // Constructor (Yapıcı Metot)
        public CarController(CarService carService, UserService userService, MarkaService markaService)
        {
            _carService = carService;
            _userService = userService;
            _markaService = markaService;
        }

        // -----------------------------------------------------------------
        // 1. TÜM ARABALARI LİSTELEME (INDEX)
        // Laravel: Route::get('/arabalar', [CarController::class,"index"]);
        // Laravel View: $A->marka->isim ve $A->user->name
        [HttpGet]
        public async Task<ActionResult<List<CarWithDetails>>> GetArabalar()
        {
            // CarService'teki o karmaşık Aggregation ($lookup) metodunu çağırıyoruz.
            var arabalar = await _carService.GetAllWithDetailsAsync();
            return Ok(arabalar); // JSON olarak (ilişkili verilerle birlikte) döndürür
        }

        // -----------------------------------------------------------------
        // 2. TEK ARABA GETİRME (EDIT - 1. Kısım)
        // Laravel: Route::get('/cars/edit/{id}', ...);
        // Laravel Metot: $araba = Car::findOrFail($id);
        [HttpGet("{id}")]
        public async Task<ActionResult<Car>> GetArabaById(string id)
        {
            var araba = await _carService.GetByIdAsync(id);
            if (araba == null)
            {
                return NotFound("Araba bulunamadı.");
            }
            return Ok(araba);
        }

        // -----------------------------------------------------------------
        // 3. FORM VERİSİ GETİRME (CREATE / EDIT - 2. Kısım)
        // Laravel: Route::get('/arabalar/create', [CarController::class,"create"]);
        // Laravel Metot: $kullanicilar = User::all(); $ziya = Marka::all();
        // .NET API: React/Frontend'in formdaki <select> (dropdown) listelerini 
        // doldurması için bu verileri sunan özel bir endpoint yapıyoruz.
        [HttpGet("form-verisi")]
        public async Task<IActionResult> GetFormData()
        {
            var kullanicilar = await _userService.GetAllAsync();
            var markalar = await _markaService.GetAllAsync();

            // İki listeyi de tek bir JSON nesnesi içinde döndürüyoruz
            return Ok(new { Kullanicilar = kullanicilar, Markalar = markalar });
        }

        // -----------------------------------------------------------------
        // 4. YENİ ARABA OLUŞTURMA (STORE)
        // Laravel: Route::post('/arabalar', [CarController::class,"store"]);

        // Frontend'den (React) gelecek JSON verisini temsil eden DTO sınıfı
        public class CreateCarDto
        {
            public string? UserId { get; set; } // Varolan kullanıcıyı seçtiyse
            public string? KullaniciAdi { get; set; } // Yeni kullanıcı oluşturacaksa
            public string? Mail { get; set; }
            public string? Sifre { get; set; }

            public string MarkaId { get; set; } = null!;
            public string Plaka { get; set; } = null!;
            public string Model { get; set; } = null!;
            public string Renk { get; set; } = null!;
            public string Tip { get; set; } = null!;
            public double Fiyat { get; set; }
            public string Kapsam { get; set; } = null!;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAraba([FromBody] CreateCarDto arabaDto)
        {
            // Laravel: $arabav = Car::where('durum', 'yikanmadi')->count();
            var sira = await _carService.GetPendingCarCountAsync() + 1;

            User? newUser = null;
            // Laravel: if (!request()->input("user_id")) { ... }
            if (string.IsNullOrEmpty(arabaDto.UserId))
            {
                // Yeni bir kullanıcı oluşturulması isteniyor
                newUser = new User
                {
                    Name = arabaDto.KullaniciAdi ?? "Yeni Kullanıcı",
                    Email = arabaDto.Mail ?? "default@mail.com",
                    Password = arabaDto.Sifre ?? "123456" // Gerçek projede HASH'lenmeli!
                };
            }

            var newCar = new Car
            {
                UserId = arabaDto.UserId ?? "", // Geçici olarak boş, servis düzeltecek
                MarkaId = arabaDto.MarkaId,
                Plaka = arabaDto.Plaka,
                Model = arabaDto.Model,
                Renk = arabaDto.Renk,
                Tip = arabaDto.Tip,
                Sira = (int)sira,
                Durum = "yikanmadi", //
                Fiyat = arabaDto.Fiyat,
                Kapsam = arabaDto.Kapsam,
                CreatedAt = DateTime.UtcNow
            };

            try
            {
                // Transaction (DB::beginTransaction) mantığını içeren servisi çağırıyoruz
                var olusanAraba = await _carService.CreateCarAndUserAsync(newCar, newUser);
                return CreatedAtAction(nameof(GetArabaById), new { id = olusanAraba.Id }, olusanAraba);
            }
            catch (Exception ex)
            {
                // Laravel: DB::rollBack(); throw $th;
                return BadRequest(new { Hata = "Kayıt sırasında bir hata oluştu.", Detay = ex.Message });
            }
        }

        // -----------------------------------------------------------------
        // 5. ARABA GÜNCELLEME (UPDATE)
        // Laravel: Route::post('/cars/update/{id}', [CarController::class, "update"]);

        // Güncelleme için de bir DTO (UserId, MarkaId, Plaka vb.)
        public class UpdateCarDto
        {
            public string? UserId { get; set; }
            public string? MarkaId { get; set; }
            public string Plaka { get; set; } = null!;
            public string Model { get; set; } = null!;
            public string Renk { get; set; } = null!;
            public string Tip { get; set; } = null!;
            public int Sira { get; set; }
            public double Fiyat { get; set; }
            public string Kapsam { get; set; } = null!;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAraba(string id, [FromBody] UpdateCarDto arabaDto)
        {
            var existingCar = await _carService.GetByIdAsync(id);
            if (existingCar == null)
            {
                return NotFound("Güncellenecek araba bulunamadı.");
            }

            // Gelen verilerle mevcut arabayı güncelle
            // Laravel: $araba->update([...]);
            existingCar.UserId = arabaDto.UserId;
            existingCar.MarkaId = arabaDto.MarkaId;
            existingCar.Plaka = arabaDto.Plaka;
            existingCar.Model = arabaDto.Model;
            existingCar.Renk = arabaDto.Renk;
            existingCar.Tip = arabaDto.Tip;
            existingCar.Sira = arabaDto.Sira;
            existingCar.Fiyat = arabaDto.Fiyat;
            existingCar.Kapsam = arabaDto.Kapsam;

            await _carService.UpdateAsync(id, existingCar);
            return NoContent(); // 204 (Başarılı)
        }

        // -----------------------------------------------------------------
        // 6. ARABA DURUMU GÜNCELLEME (DURUM)
        // Laravel: Route::post('/cars/durum/{id}', [CarController::class, "durum"]);

        // Not: REST standardında kısmi güncelleme için POST yerine PATCH kullanılır
        [HttpPatch("{id}/durum-degistir")]
        public async Task<IActionResult> UpdateArabaDurum(string id)
        {
            var existingCar = await _carService.GetByIdAsync(id);
            if (existingCar == null)
            {
                return NotFound("Araba bulunamadı.");
            }

            // Laravel: $araba->update(["durum" => ...]);
            await _carService.UpdateDurumAsync(existingCar);
            return Ok(new { Mesaj = "Durum güncellendi." });
        }
    }
}