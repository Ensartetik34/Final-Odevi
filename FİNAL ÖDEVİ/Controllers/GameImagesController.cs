using FİNAL_ÖDEVİ.Data;
using FİNAL_ÖDEVİ.DTOs;
using FİNAL_ÖDEVİ.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FİNAL_ÖDEVİ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameImagesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GameImagesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.GameImages.Include(x => x.Game).ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create(GameImageDto dto)
        {
            var item = new GameImage
            {
                ImageUrl = dto.ImageUrl,
                Caption = dto.Caption,
                GameId = dto.GameId
            };
            _context.GameImages.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, GameImageDto dto)
        {
            var item = await _context.GameImages.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            item.ImageUrl = dto.ImageUrl;
            item.Caption = dto.Caption;
            item.GameId = dto.GameId;
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.GameImages.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            _context.GameImages.Remove(item);
            await _context.SaveChangesAsync();
            return Ok("Silindi");
        }
    }
}