using OtoYikamaApi.Services;


var MyAllowSpecificOrigins = "_myAllowSpecificOrigins"; // Bunu dosyanýn en üstüne (using'lerin altýna) ekleyin

// ...

var builder = WebApplication.CreateBuilder(args);

// ---- CORS AYARINI BURAYA EKLEYÝN ----
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.WithOrigins("http://127.0.0.1:5500", // VS Code "Live Server" için
                                             "null") // index.html'i dosyadan açmak için (file://)
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});
// ---- CORS BÝTTÝ ----

// ... (builder.Services.Configure<DatabaseSettings>... vb. kodlarýnýz)

// ---- BAÐIMLILIKLARI (SERVÝSLERÝ) KAYDETME ----

// 1. appsettings.json'daki "OtoYikamaDatabase" bölümünü DatabaseSettings sýnýfýna baðla
builder.Services.Configure<DatabaseSettings>(
    builder.Configuration.GetSection("OtoYikamaDatabase"));

// 2. MarkaService'i sisteme "Singleton" olarak ekle (Proje boyunca tek bir örneði kullanýlýr)
builder.Services.AddSingleton<MarkaService>();
builder.Services.AddSingleton<UserService>(); 
builder.Services.AddSingleton<CarService>();

// (Daha sonra CarService ve UserService'i de buraya ekleyeceðiz)
// ---- KAYIT BÝTTÝ ----

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// ...
app.UseHttpsRedirection();

app.UseCors(MyAllowSpecificOrigins); // <--- BU SATIRI EKLEYÝN

app.UseAuthorization();
// ...

app.Run();
