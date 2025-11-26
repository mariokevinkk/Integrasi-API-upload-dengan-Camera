using CodingAcademy.Backend.Data;
using Microsoft.AspNetCore.Builder; // Diperlukan di beberapa versi .NET
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.Features;

var builder = WebApplication.CreateBuilder(args);

// =========================
// 🧩 Database Configuration
// =========================
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// =========================
// 🌐 Add Controllers & CORS Services
// =========================
builder.Services.AddControllers();

// Mendaftarkan Layanan CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins", policy =>
    {
        policy.WithOrigins(
            "https://localhost:7037",
            "http://localhost:7037",
            "http://10.0.2.2:5168",
            "http://<IP_KOMPUTER_LOKAL>:5168"
        )
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});

// =========================
// 📘 Swagger / OpenAPI Services
// =========================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("http://localhost:5168/") // <-- alamat backend API
});

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 10 * 1024 * 1024; // 10 MB
});


var app = builder.Build();

// =========================
// ⚙️ Middleware pipeline
// =========================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection(); // Biarkan baris ini di-komen atau dihapus untuk menghindari warning di dev

// ✅ Aktifkan CORS sebelum Authorization dan Controller Mapping
app.UseCors("AllowAllOrigins");

app.UseAuthorization();
app.UseStaticFiles();


app.MapControllers();

app.Run();