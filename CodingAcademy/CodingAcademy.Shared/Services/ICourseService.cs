using CodingAcademy.Shared.DTOs;
using Microsoft.AspNetCore.Components.Forms;

namespace CodingAcademy.Shared.Services
{
    public interface ICourseService
    {
        // Read All
        Task<List<CourseDto>?> GetCoursesAsync();

        // Read By ID
        Task<CourseDto?> GetCourseByIdAsync(int id);

        // Create
        Task<CourseDto?> CreateCourseAsync(CourseCreateUpdateDto course);

        // Update
        Task UpdateCourseAsync(int id, CourseCreateUpdateDto course);

        // Delete
        Task DeleteCourseAsync(int id);
        Task UploadCourseCoverAsync(int courseId, IBrowserFile file);


        // Menambahkan method untuk mendapatkan daftar trainer
        Task<List<TrainerSimpleDto>> GetTrainersAsync();  // Menambahkan metode ini
                                                          // Di dalam interface ICourseService.cs
        Task<IBrowserFile?> CreateFileFromDataUrlAsync(string dataUrl, string fileName);
        Task UploadCourseCoverFromDataUrlAsync(int courseId, string dataUrl, string fileName);
    }
}
