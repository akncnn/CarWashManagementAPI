using Microsoft.AspNetCore.Mvc; // .NET'in Controller özelliklerini kullanmak için
using OtoYikamaApi.Models; // Modellerimizi kullanmak için
using OtoYikamaApi.Services; // Servislerimizi kullanmak için

namespace OtoYikamaApi.Controllers
{
    // [ApiController] -> Bu sınıfın bir API Controller'ı olduğunu belirtir.
    [ApiController]
    // [Route("api/markalar")] -> Bu Controller'daki tüm metotların ana URL'si.
    // Laravel'deki web.php'de Route::group(['prefix' => 'api/markalar'], ...) gibi.
    [Route("api/markalar")]
    public class MarkaController : ControllerBase // Laravel'de "extends Controller" karşılığı
    {
        // MarkaService'i içeri almak için (Dependency Injection)
        private readonly MarkaService _markaService;

        // Bu "Constructor" (Yapıcı Metot), Program.cs'te kaydettiğimiz
        // MarkaService'i otomatik olarak "enjekte eder".
        public MarkaController(MarkaService markaService)
        {
            _markaService = markaService;
        }

        // -----------------------------------------------------------------
        // 1. TÜM MARKALARI LİSTELEME (INDEX)
        // Laravel: Route::get('/markalar', [MarkaController::class,"index"]);
        // Laravel Metot: public function index() { $ziya = Marka::all(); ... }
        [HttpGet] // Bu metot GET isteklerine cevap verir -> (GET api/markalar)
        public async Task<ActionResult<List<Marka>>> GetMarkalar()
        {
            var markalar = await _markaService.GetAllAsync();

            // Laravel: return view("markalar.list", ["akin" => $ziya]);
            // .NET API: return Ok(markalar); (JSON olarak veriyi döndürür)
            return Ok(markalar);
        }

        // -----------------------------------------------------------------
        // 2. TEK MARKA GETİRME (SHOW / EDIT)
        // Laravel: Route::get('/markalar/edit/{id}', [MarkaController::class,"edit"]);
        // Laravel Metot: public function edit($id) { $Mid = Marka::findOrFail($id); ... }
        [HttpGet("{id}")] // -> (GET api/markalar/ABC12345)
        public async Task<ActionResult<Marka>> GetMarkaById(string id)
        {
            var marka = await _markaService.GetByIdAsync(id);
            if (marka == null)
            {
                // Laravel'deki findOrFail'in yaptığı iş: Bulamazsa 404 döndür.
                return NotFound("Marka bulunamadı.");
            }
            return Ok(marka);
        }

        // -----------------------------------------------------------------
        // 3. YENİ MARKA OLUŞTURMA (STORE)
        // Laravel: Route::post('/markalar', [MarkaController::class,"store"]);
        // Laravel Metot: public function store() { Marka::create([...]); }

        // Gelen JSON'u ("{"isim": "Yeni Marka"}") yakalamak için bir DTO (Data Transfer Object)
        // Laravel'deki "Request" sınıfı gibi düşünebilirsiniz.
        public class CreateMarkaDto
        {
            public string Isim { get; set; } = null!;
        }

        [HttpPost] // -> (POST api/markalar)
        // [FromBody] -> Gelen verinin JSON body içinde olduğunu belirtir.
        public async Task<ActionResult<Marka>> CreateMarka([FromBody] CreateMarkaDto markaDto)
        {
            // Laravel: request()->input("isim")
            var newMarka = new Marka
            {
                Isim = markaDto.Isim
            };

            await _markaService.CreateAsync(newMarka);

            // Laravel: return redirect()->to("/markalar");
            // .NET API: Oluşturulan kaynağın (201) bilgisini ve kendisini döndürürüz.
            // Bu, "GetMarkaById" metodunun URL'sini ("api/markalar/YENI_ID") döner.
            return CreatedAtAction(nameof(GetMarkaById), new { id = newMarka.Id }, newMarka);
        }

        // -----------------------------------------------------------------
        // 4. MARKA GÜNCELLEME (UPDATE)
        // Laravel: Route::post('/markalar/update/{id}', [MarkaController::class, "update"]);
        // Laravel Metot: public function update($id) { ... $M->update([...]); }

        // Not: REST standardında güncelleme için POST yerine PUT kullanılır.
        [HttpPut("{id}")] // -> (PUT api/markalar/ABC12345)
        public async Task<IActionResult> UpdateMarka(string id, [FromBody] CreateMarkaDto markaDto)
        {
            var existingMarka = await _markaService.GetByIdAsync(id);
            if (existingMarka == null)
            {
                return NotFound("Güncellenecek marka bulunamadı.");
            }

            // Laravel: $M->update(["isim" => request()->input("isim")]);
            existingMarka.Isim = markaDto.Isim;
            await _markaService.UpdateAsync(id, existingMarka);

            // Laravel: return redirect()->to('/markalar');
            // .NET API: 204 No Content (Başarılı, dönecek içerik yok) döndürürüz.
            return NoContent();
        }

        // -----------------------------------------------------------------
        // 5. MARKA SİLME (DESTROY)
        // Laravel: Route::post('/markalar/delete/{id}', [MarkaController::class,"destroy"]);
        // Laravel Metot: public function destroy($id) { ... }

        // Not: REST standardında silme için POST yerine DELETE kullanılır.
        [HttpDelete("{id}")] // -> (DELETE api/markalar/ABC12345)
        public async Task<IActionResult> DeleteMarka(string id)
        {
            // Servisimizdeki araç kontrol mantığı
            var (success, message) = await _markaService.DeleteAsync(id);

            if (!success)
            {
                // Laravel: return view("markalar.error");
                // .NET API: 400 Bad Request (Hata) ve JSON hata mesajı döndürürüz.
                return BadRequest(new { Hata = message });
            }

            // Laravel: return redirect()->to('/markalar');
            // .NET API: 200 OK (Başarılı) ve JSON mesajı döndürürüz.
            return Ok(new { Mesaj = message });
        }
    }
}