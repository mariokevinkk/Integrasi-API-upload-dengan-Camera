using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

// Namespace harus sesuai dengan nama proyek
namespace CodingAcademy.Backend.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int DurationHours { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        // Kunci Asing
        [ForeignKey("Trainer")]
        public int TrainerId { get; set; }

        // Properti Navigasi
        public Trainer Trainer { get; set; } = null!;
        public string? CoverImage { get; set; }
    }
}