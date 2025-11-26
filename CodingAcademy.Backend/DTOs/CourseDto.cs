using CodingAcademy.Backend.Models; // Agar tahu tipe data dasar

namespace CodingAcademy.Backend.DTOs
{
    public class CourseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DurationHours { get; set; }
        public decimal Price { get; set; }
        public string? CoverImage { get; set; }


        // Properti yang menggunakan DTO sederhana untuk mencegah siklus
        public TrainerSimpleDto Trainer { get; set; } = null!;

    }
}