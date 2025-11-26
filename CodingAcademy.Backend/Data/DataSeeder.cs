using Microsoft.EntityFrameworkCore;
using CodingAcademy.Backend.Models; // Import Models Anda

// Namespace harus sesuai dengan nama proyek
namespace CodingAcademy.Backend.Data
{
    public static class DataSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            // 1. Seed Trainer Data
            modelBuilder.Entity<Trainer>().HasData(
                new Trainer
                {
                    Id = 1,
                    Name = "Budi Hartono",
                    Email = "budi.h@codingacademy.com",
                    Phone = "081211112222",
                    Address = "Jl. Pendidikan No. 1, Jakarta",
                    Expertise = "ASP.NET Core & C#"
                },
                new Trainer
                {
                    Id = 2,
                    Name = "Siti Aminah",
                    Email = "siti.a@codingacademy.com",
                    Phone = "081233334444",
                    Address = "Komplek Digital Blok C, Bandung",
                    Expertise = "React & JavaScript"
                }
            );

            // 2. Seed Course Data
            modelBuilder.Entity<Course>().HasData(
                new Course
                {
                    Id = 101,
                    Title = "Backend Level Pemula: Database Hingga API",
                    Description = "Membangun Web API RESTful dengan .NET 8 dan Entity Framework.",
                    DurationHours = 40,
                    Price = 150.00M,
                    TrainerId = 1
                },
                new Course
                {
                    Id = 102,
                    Title = "Frontend Modern: React dan TypeScript",
                    Description = "Pelajari pengembangan aplikasi web modern dengan standar industri.",
                    DurationHours = 35,
                    Price = 120.50M,
                    TrainerId = 2
                }
            );
        }
    }
}