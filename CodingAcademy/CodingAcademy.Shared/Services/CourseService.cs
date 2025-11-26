
using CodingAcademy.Shared.DTOs;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace CodingAcademy.Shared.Services
{
    public class CourseService : ICourseService
    {
        private readonly HttpClient _httpClient;
        private readonly IJSRuntime _jsRuntime;
        private const string BaseUrl = "api/Course";

        public CourseService(HttpClient httpClient, IJSRuntime jsRuntime)
        {
            _httpClient = httpClient;
            _jsRuntime = jsRuntime; // <-- Injeksi
        }

        public async Task<List<CourseDto>?> GetCoursesAsync() =>
            await _httpClient.GetFromJsonAsync<List<CourseDto>>(BaseUrl);

        public async Task<CourseDto?> GetCourseByIdAsync(int id) =>
            await _httpClient.GetFromJsonAsync<CourseDto>($"{BaseUrl}/{id}");

        public async Task<CourseDto?> CreateCourseAsync(CourseCreateUpdateDto course)
        {
            var response = await _httpClient.PostAsJsonAsync(BaseUrl, course);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<CourseDto>();
        }

        public async Task UpdateCourseAsync(int id, CourseCreateUpdateDto course)
        {
            var response = await _httpClient.PutAsJsonAsync($"{BaseUrl}/{id}", course);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteCourseAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"{BaseUrl}/{id}");
            response.EnsureSuccessStatusCode();
        }
        public async Task<IBrowserFile?> CreateFileFromDataUrlAsync(string dataUrl, string fileName)
        {
            // 1. Definisikan MIME type dan data Base64
            var parts = dataUrl.Split(',');
            if (parts.Length != 2) return null;

            var base64Data = parts[1];
            var mimeType = parts[0].Split(';')[0].Split(':')[1];

            // 2. Konversi Base64 string menjadi array byte
            byte[] fileBytes = Convert.FromBase64String(base64Data);

            // 3. Buat MemoryStream dari bytes
            var stream = new MemoryStream(fileBytes);

            // 4. Buat objek IBrowserFile virtual (Menggunakan helper internal, jika tersedia, atau Custom implementation)
            // KARENA KITA TIDAK BISA MEMBUAT IBrowserFile DENGAN MUDAH, KITA AKAN RETURN NULL 
            // DAN MENGUBAH LOGIKA UPLOAD AGAR MENGGUNAKAN STREAM.
            // **TIDAK MUNGKIN MENGEMBALIKAN IBrowserFile YANG VALID TANPA KODE YANG SANGAT KOMPLEKS**
            // **ATAU MEMANIPULASI API INTERNAL BLazor.**

            // Kita akan ubah logika di HandleValidSubmit untuk langsung memanggil fungsi upload yang baru.
            return null; // Return null karena implementasi IBrowserFile terlalu sulit.
        }
        public async Task UploadCourseCoverFromDataUrlAsync(int courseId, string dataUrl, string fileName)
        {
            // 1. Pisahkan Data URL
            var parts = dataUrl.Split(',');
            if (parts.Length != 2) throw new ArgumentException("Invalid Data URL format.");

            var base64Data = parts[1];
            var mimeType = parts[0].Split(';')[0].Split(':')[1];

            // 2. Konversi Base64 menjadi bytes dan Stream
            byte[] fileBytes = Convert.FromBase64String(base64Data);
            var stream = new MemoryStream(fileBytes);

            // 3. Siapkan konten multipart/form-data
            using var content = new MultipartFormDataContent();

            // 4. Tambahkan StreamContent ke konten
            var fileContent = new StreamContent(stream);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(mimeType);

            // Kirim dengan nama key "file" agar sesuai dengan backend
            content.Add(fileContent, "file", fileName);

            // 5. Kirim POST request
            var response = await _httpClient.PostAsync($"api/course/{courseId}/upload-cover", content);
            response.EnsureSuccessStatusCode();
        }
        public async Task UploadCourseCoverAsync(int courseId, IBrowserFile file)
        {
            try
            {
                var content = new MultipartFormDataContent();
                var fileContent = new StreamContent(file.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024)); // Max 10 MB
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

                content.Add(fileContent, "file", file.Name);

                var response = await _httpClient.PostAsync($"api/course/{courseId}/upload-cover", content);
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error uploading cover: {ex.Message}");
            }
        }

        public async Task<List<TrainerSimpleDto>> GetTrainersAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<TrainerSimpleDto>>("api/Trainer");
        }
    }
}