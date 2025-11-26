using CodingAcademy.Backend.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CodingAcademy.Backend.DTOs;
using CodingAcademy.Backend.Models;


[ApiController]
[Route("api/[controller]")]
public class TrainerController : ControllerBase
{
    private readonly AppDbContext _context;

    public TrainerController(AppDbContext context)
    {
        _context = context;
    }

    // ------------------------------------
    // READ ALL (R)
    // ------------------------------------
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TrainerDto>>> GetTrainers()
    {
        var trainers = await _context.Trainers
            .Include(t => t.Courses)
            .ToListAsync();

        var trainerDtos = trainers.Select(t => new TrainerDto
        {
            Id = t.Id,
            Name = t.Name,
            Email = t.Email,
            Phone = t.Phone,
            Address = t.Address,
            Expertise = t.Expertise,
            Courses = t.Courses.Select(c => new CourseSimpleDto
            {
                Id = c.Id,
                Title = c.Title,
                DurationHours = c.DurationHours
            }).ToList()
        }).ToList();

        return Ok(trainerDtos);
    }

    // ------------------------------------
    // READ BY ID (R)
    // ------------------------------------
    [HttpGet("{id}")]
    public async Task<ActionResult<TrainerDto>> GetTrainer(int id)
    {
        var trainer = await _context.Trainers
            .Include(t => t.Courses)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (trainer == null)
        {
            return NotFound();
        }

        var trainerDto = new TrainerDto
        {
            Id = trainer.Id,
            Name = trainer.Name,
            Email = trainer.Email,
            Phone = trainer.Phone,
            Address = trainer.Address,
            Expertise = trainer.Expertise,
            Courses = trainer.Courses.Select(c => new CourseSimpleDto
            {
                Id = c.Id,
                Title = c.Title,
                DurationHours = c.DurationHours
            }).ToList()
        };

        return trainerDto;
    }

    // ------------------------------------
    // CREATE (C)
    // ------------------------------------
    [HttpPost]
    public async Task<ActionResult<TrainerDto>> PostTrainer(TrainerCreateUpdateDto trainerDto)
    {
        var trainer = new Trainer
        {
            Name = trainerDto.Name,
            Email = trainerDto.Email,
            Phone = trainerDto.Phone,
            Address = trainerDto.Address,
            Expertise = trainerDto.Expertise
        };

        _context.Trainers.Add(trainer);
        await _context.SaveChangesAsync();

        var resultDto = new TrainerDto
        {
            Id = trainer.Id,
            Name = trainer.Name,
            Email = trainer.Email,
            Phone = trainer.Phone,
            Address = trainer.Address,
            Expertise = trainer.Expertise,
            Courses = new List<CourseSimpleDto>()
        };

        return CreatedAtAction(nameof(GetTrainer), new { id = resultDto.Id }, resultDto);
    }

    // ------------------------------------
    // UPDATE (U) 
    // ------------------------------------
    [HttpPut("{id}")]
    public async Task<IActionResult> PutTrainer(int id, TrainerCreateUpdateDto trainerDto)
    {
        // Cari trainer berdasarkan ID
        var trainer = await _context.Trainers.FindAsync(id);
        if (trainer == null)
        {
            return NotFound(); // Jika trainer tidak ditemukan
        }

        // Update data trainer
        trainer.Name = trainerDto.Name;
        trainer.Email = trainerDto.Email;
        trainer.Phone = trainerDto.Phone;
        trainer.Address = trainerDto.Address;
        trainer.Expertise = trainerDto.Expertise;

        // Tandai entitas sebagai diubah
        _context.Entry(trainer).State = EntityState.Modified;

        try
        {
            // Simpan perubahan ke database
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!TrainerExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent(); // Jika berhasil, mengembalikan status NoContent (204)
    }

    // ------------------------------------
    // DELETE (D)
    // ------------------------------------
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTrainer(int id)
    {
        var trainer = await _context.Trainers.FindAsync(id);
        if (trainer == null)
        {
            return NotFound();
        }

        _context.Trainers.Remove(trainer);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // Helper untuk memeriksa apakah trainer ada
    private bool TrainerExists(int id)
    {
        return _context.Trainers.Any(e => e.Id == id);
    }
}
