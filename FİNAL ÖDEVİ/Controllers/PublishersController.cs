using FİNAL_ÖDEVİ.Data;
using FİNAL_ÖDEVİ.DTOs;
using FİNAL_ÖDEVİ.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FİNAL_ÖDEVİ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PublishersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PublishersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _context.Publishers.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Create(PublisherDto dto)
        {
            var item = new Publisher { Name = dto.Name, Website = dto.Website };
            _context.Publishers.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PublisherDto dto)
        {
            var item = await _context.Publishers.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            item.Name = dto.Name;
            item.Website = dto.Website;
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Publishers.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            _context.Publishers.Remove(item);
            await _context.SaveChangesAsync();
            return Ok("Silindi");
        }
    }
}