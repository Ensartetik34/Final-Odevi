using FİNAL_ÖDEVİ.Data;
using FİNAL_ÖDEVİ.DTOs;
using FİNAL_ÖDEVİ.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FİNAL_ÖDEVİ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReviewsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var reviews = await _context.Reviews
                .Include(r => r.Game)
                .Include(r => r.User)
                .ToListAsync();
            return Ok(reviews);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ReviewDto dto)
        {
            var item = new Review
            {
                Comment = dto.Comment,
                Score = dto.Score,
                GameId = dto.GameId,
                UserId = dto.UserId
            };
            _context.Reviews.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ReviewDto dto)
        {
            var item = await _context.Reviews.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            item.Comment = dto.Comment;
            item.Score = dto.Score;
            item.GameId = dto.GameId;
            item.UserId = dto.UserId;
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Reviews.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            _context.Reviews.Remove(item);
            await _context.SaveChangesAsync();
            return Ok("Silindi");
        }
    }
}