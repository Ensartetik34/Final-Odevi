using FİNAL_ÖDEVİ.Data;
using FİNAL_ÖDEVİ.DTOs;
using FİNAL_ÖDEVİ.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
//update1
namespace FİNAL_ÖDEVİ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AchievementsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AchievementsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Achievements.Include(a => a.Game).ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create(AchievementDto dto)
        {
            var item = new Achievement
            {
                Title = dto.Title,
                Description = dto.Description,
                Points = dto.Points,
                GameId = dto.GameId
            };
            _context.Achievements.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, AchievementDto dto)
        {
            var item = await _context.Achievements.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            item.Title = dto.Title;
            item.Description = dto.Description;
            item.Points = dto.Points;
            item.GameId = dto.GameId;
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Achievements.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            _context.Achievements.Remove(item);
            await _context.SaveChangesAsync();
            return Ok("Silindi");
        }
    }
}