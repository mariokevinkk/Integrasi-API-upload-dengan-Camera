namespace CodingAcademy.Backend.DTOs
{
    public class TrainerCreateUpdateDto
    {
        // ID tidak diperlukan karena dibuat oleh database
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Expertise { get; set; } = string.Empty;
    }
}