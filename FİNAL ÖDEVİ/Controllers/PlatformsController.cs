using FİNAL_ÖDEVİ.Data;
using FİNAL_ÖDEVİ.DTOs;
using FİNAL_ÖDEVİ.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FİNAL_ÖDEVİ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlatformsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PlatformsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _context.Platforms.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Create(PlatformDto dto)
        {
            var item = new Platform { Name = dto.Name };
            _context.Platforms.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PlatformDto dto)
        {
            var item = await _context.Platforms.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            item.Name = dto.Name;
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Platforms.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            _context.Platforms.Remove(item);
            await _context.SaveChangesAsync();
            return Ok("Silindi");
        }
    }
}