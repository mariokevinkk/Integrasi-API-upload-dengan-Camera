using CodingAcademy.Backend.Models;

namespace CodingAcademy.Backend.DTOs
{
    // DTO untuk response Trainer
    public class TrainerDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Expertise { get; set; } = string.Empty;

        // Daftar Course yang diajar. Kita tidak perlu CourseDto di sini, 
        // cukup properti dasar Course.
        public ICollection<CourseSimpleDto> Courses { get; set; } = new List<CourseSimpleDto>();
    }

    // DTO sederhana untuk Course agar tidak menyertakan Trainer di dalamnya (mencegah siklus)
    public class CourseSimpleDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int DurationHours { get; set; }
    }
}