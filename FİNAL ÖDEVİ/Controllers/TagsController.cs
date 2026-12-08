using FİNAL_ÖDEVİ.Data;
using FİNAL_ÖDEVİ.DTOs;
using FİNAL_ÖDEVİ.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FİNAL_ÖDEVİ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TagsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _context.Tags.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Create(TagDto dto)
        {
            var item = new Tag { Name = dto.Name };
            _context.Tags.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TagDto dto)
        {
            var item = await _context.Tags.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            item.Name = dto.Name;
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Tags.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            _context.Tags.Remove(item);
            await _context.SaveChangesAsync();
            return Ok("Silindi");
        }
    }
}