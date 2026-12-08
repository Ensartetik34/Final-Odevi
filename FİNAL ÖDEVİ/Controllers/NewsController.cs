using FİNAL_ÖDEVİ.Data;
using FİNAL_ÖDEVİ.DTOs;
using FİNAL_ÖDEVİ.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FİNAL_ÖDEVİ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NewsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NewsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.News.Include(x => x.Game).ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create(NewsDto dto)
        {
            var item = new News
            {
                Title = dto.Title,
                Content = dto.Content,
                GameId = dto.GameId
            };
            _context.News.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, NewsDto dto)
        {
            var item = await _context.News.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            item.Title = dto.Title;
            item.Content = dto.Content;
            item.GameId = dto.GameId;
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.News.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            _context.News.Remove(item);
            await _context.SaveChangesAsync();
            return Ok("Silindi");
        }
    }
}