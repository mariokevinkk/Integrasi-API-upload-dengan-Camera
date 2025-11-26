using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using System.Net.Http;
using System;
// Pastikan using untuk Services dari Shared ada
using CodingAcademy.Shared.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// ... kode yang sudah ada ...
string baseAddress;

#if ANDROID
baseAddress = "http://10.0.2.2:5168/";
#elif WINDOWS
baseAddress = "http://localhost:5168/";
#else
baseAddress = "http://localhost:5168/";
#endif
// --- REGISTRASI SERVICE DARI SHARED (Perbaikan FQN) ---

// 1. Daftarkan HttpClient (Harus ada)
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(baseAddress)

});
builder.Services.AddSingleton<IFormFactor, FormFactor>();
// 2. Daftarkan Service Course (Sudah diperbaiki)
builder.Services.AddScoped<ICourseService, CodingAcademy.Shared.Services.CourseService>();

// 3. Daftarkan Service Trainer (WAJIB DIPERBAIKI DENGAN FQN)
builder.Services.AddScoped<ITrainerService, CodingAcademy.Shared.Services.TrainerService>();
//       ^ Interface             ^ Implementasi class dengan FQN

// ... Registrasi service lainnya seperti IFormFactor ...

// --- AKHIR REGISTRASI SERVICE ---

await builder.Build().RunAsync();