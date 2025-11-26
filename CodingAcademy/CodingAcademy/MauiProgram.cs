using CodingAcademy.Shared.Services;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using System;

namespace CodingAcademy
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            // 🧩 Tentukan BaseAddress yang sesuai platform
            string baseAddress;

#if ANDROID
            // Android emulator → gunakan 10.0.2.2 untuk akses host PC
            baseAddress = "http://10.0.2.2:5168/";
#elif IOS || MACCATALYST
            baseAddress = "http://localhost:5168/";
#else
            // Windows / Default
            baseAddress = "http://localhost:5168/";
#endif

            // 🧠 Registrasi Blazor WebView
            builder.Services.AddMauiBlazorWebView();

            // 🧩 Registrasi FormFactor (helper platform)
            builder.Services.AddSingleton<IFormFactor, FormFactor>();

            // 🧩 Registrasi HttpClient global (bisa dipakai service mana pun)
            builder.Services.AddScoped(sp =>
            {
                var handler = new HttpClientHandler();

#if DEBUG
                // Abaikan SSL error hanya di development
                handler.ServerCertificateCustomValidationCallback =
                    (message, cert, chain, errors) => true;
#endif
                return new HttpClient(handler)
                {
                    BaseAddress = new Uri(baseAddress)
                };
            });

            // 🧩 Registrasi service utama (pakai DI)
            builder.Services.AddScoped<ICourseService, CourseService>();
            builder.Services.AddScoped<ITrainerService, TrainerService>();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
