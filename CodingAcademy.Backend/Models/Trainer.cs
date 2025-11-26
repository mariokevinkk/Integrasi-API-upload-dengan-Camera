using System.ComponentModel.DataAnnotations;

namespace CodingAcademy.Backend.Models
{
    public class Trainer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string Expertise { get; set; } = string.Empty;

        // Properti Navigasi
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}