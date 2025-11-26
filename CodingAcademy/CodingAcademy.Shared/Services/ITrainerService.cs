
using CodingAcademy.Shared.DTOs;

namespace CodingAcademy.Shared.Services
{
    public interface ITrainerService
    {
        // Read All
        Task<List<TrainerDto>?> GetTrainersAsync();

        // Read By ID
        Task<TrainerDto?> GetTrainerByIdAsync(int id);

        // Create
        Task<TrainerDto?> CreateTrainerAsync(TrainerCreateUpdateDto trainer);

        // Update
        Task UpdateTrainerAsync(int id, TrainerCreateUpdateDto trainer);

        // Delete
        Task DeleteTrainerAsync(int id);
    }
}