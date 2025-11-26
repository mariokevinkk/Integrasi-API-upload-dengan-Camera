using CodingAcademy.Shared.Models; // Agar tahu tipe data dasar
using CodingAcademy.Shared.DTOs; // Untuk referensi DTO terkait

namespace CodingAcademy.Shared.DTOs
{
    public class CourseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DurationHours { get; set; }
        public decimal Price { get; set; }

        // Properti yang menggunakan DTO sederhana untuk mencegah siklus
        public TrainerSimpleDto Trainer { get; set; } = null!;
        public string? CoverImage { get; set; }
    }
}