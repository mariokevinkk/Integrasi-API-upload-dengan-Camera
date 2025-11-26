using System;
using Microsoft.JSInterop;

namespace CodingAcademy.Shared.Services
{
    public class FormFactor : IFormFactor
    {
        private readonly IJSRuntime _jsRuntime;

        public FormFactor(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public string GetFormFactor()
        {
            try
            {
                // Panggil JavaScript secara sinkron menggunakan helper (blokir)
                var width = _jsRuntime.InvokeAsync<int>("getScreenWidth").GetAwaiter().GetResult();

                if (width < 768)
                    return "Mobile";
                else if (width < 1024)
                    return "Tablet";
                else
                    return "Desktop";
            }
            catch
            {
                return "Unknown";
            }
        }

        public string GetPlatform()
        {
            try
            {
                var platform = _jsRuntime.InvokeAsync<string>("getPlatform").GetAwaiter().GetResult();
                return platform ?? "Unknown";
            }
            catch
            {
                return "Unknown";
            }
        }
    }
}
