using Microsoft.EntityFrameworkCore;
using CodingAcademy.Backend.Models; // Import Models Anda

// Namespace harus sesuai dengan nama proyek
namespace CodingAcademy.Backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; } = null!;
        public DbSet<Trainer> Trainers { get; set; } = null!;

        // Metode untuk Data Seeding
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Panggil metode seeder
            DataSeeder.Seed(modelBuilder);
        }
    }
}