using FİNAL_ÖDEVİ.Data;
using FİNAL_ÖDEVİ.DTOs;
using FİNAL_ÖDEVİ.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FİNAL_ÖDEVİ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DLCsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DLCsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.DLCs.Include(d => d.Game).ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create(DLCDto dto)
        {
            var item = new DLC
            {
                Name = dto.Name,
                Price = dto.Price,
                ReleaseYear = dto.ReleaseYear,
                GameId = dto.GameId
            };
            _context.DLCs.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, DLCDto dto)
        {
            var item = await _context.DLCs.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            item.Name = dto.Name;
            item.Price = dto.Price;
            item.ReleaseYear = dto.ReleaseYear;
            item.GameId = dto.GameId;
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.DLCs.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            _context.DLCs.Remove(item);
            await _context.SaveChangesAsync();
            return Ok("Silindi");
        }
    }
}