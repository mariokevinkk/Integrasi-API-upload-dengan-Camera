using CodingAcademy.Shared.DTOs;
using System.Net.Http.Json;

namespace CodingAcademy.Shared.Services
{
    public class TrainerService : ITrainerService
    {
        private readonly HttpClient _httpClient;

        public TrainerService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Mendapatkan daftar trainer
        public async Task<List<TrainerDto>?> GetTrainersAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<TrainerDto>>("api/Trainer");
        }

        // Mendapatkan trainer berdasarkan ID
        public async Task<TrainerDto?> GetTrainerByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<TrainerDto>($"api/Trainer/{id}");
        }

        // Membuat trainer baru
        public async Task<TrainerDto?> CreateTrainerAsync(TrainerCreateUpdateDto trainer)
        {
            var response = await _httpClient.PostAsJsonAsync("api/Trainer", trainer);
            if (response.IsSuccessStatusCode)
            {
                // Jika sukses, mengembalikan data trainer yang baru dibuat
                return await response.Content.ReadFromJsonAsync<TrainerDto>();
            }
            return null;
        }

        // Memperbarui data trainer
        public async Task UpdateTrainerAsync(int id, TrainerCreateUpdateDto trainer)
        {
            await _httpClient.PutAsJsonAsync($"api/Trainer/{id}", trainer);

        }

        // Menghapus trainer
        public async Task DeleteTrainerAsync(int id)
        {
            await _httpClient.DeleteAsync($"api/Trainer/{id}");
        }
    }
}
