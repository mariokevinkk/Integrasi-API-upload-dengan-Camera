namespace CodingAcademy.Backend.DTOs
{
    // DTO untuk Course agar tidak menyertakan daftar Courses lagi
    public class TrainerSimpleDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Expertise { get; set; } = string.Empty;
    }
}