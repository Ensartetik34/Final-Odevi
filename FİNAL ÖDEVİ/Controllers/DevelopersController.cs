using FİNAL_ÖDEVİ.Data;
using FİNAL_ÖDEVİ.DTOs;
using FİNAL_ÖDEVİ.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FİNAL_ÖDEVİ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DevelopersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DevelopersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _context.Developers.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Create(DeveloperDto dto)
        {
            var item = new Developer { Name = dto.Name, Country = dto.Country };
            _context.Developers.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, DeveloperDto dto)
        {
            var item = await _context.Developers.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            item.Name = dto.Name;
            item.Country = dto.Country;
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Developers.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            _context.Developers.Remove(item);
            await _context.SaveChangesAsync();
            return Ok("Silindi");
        }
    }
}