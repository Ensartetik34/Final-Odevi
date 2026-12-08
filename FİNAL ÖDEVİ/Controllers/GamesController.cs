using FİNAL_ÖDEVİ.Data;
using FİNAL_ÖDEVİ.DTOs;
using FİNAL_ÖDEVİ.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FİNAL_ÖDEVİ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GamesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GamesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var games = await _context.Games
                .Include(g => g.Category)
                .Include(g => g.Platform)
                .Include(g => g.Developer)
                .Include(g => g.Publisher)
                .ToListAsync();
            return Ok(games);
        }

        [HttpPost]
        public async Task<IActionResult> Create(GameDto dto)
        {
            var item = new Game
            {
                Title = dto.Title,
                ReleaseYear = dto.ReleaseYear,
                Rating = dto.Rating,
                CategoryId = dto.CategoryId,
                PlatformId = dto.PlatformId,
                DeveloperId = dto.DeveloperId,
                PublisherId = dto.PublisherId
            };
            _context.Games.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, GameDto dto)
        {
            var item = await _context.Games.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            item.Title = dto.Title;
            item.ReleaseYear = dto.ReleaseYear;
            item.Rating = dto.Rating;
            item.CategoryId = dto.CategoryId;
            item.PlatformId = dto.PlatformId;
            item.DeveloperId = dto.DeveloperId;
            item.PublisherId = dto.PublisherId;
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Games.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            _context.Games.Remove(item);
            await _context.SaveChangesAsync();
            return Ok("Silindi");
        }
    }
}