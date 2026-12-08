using FİNAL_ÖDEVİ.Data;
using FİNAL_ÖDEVİ.DTOs;
using FİNAL_ÖDEVİ.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FİNAL_ÖDEVİ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WishlistsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WishlistsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Wishlists
                .Include(x => x.User)
                .Include(x => x.Game)
                .ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create(WishlistDto dto)
        {
            var item = new Wishlist
            {
                UserId = dto.UserId,
                GameId = dto.GameId
            };
            _context.Wishlists.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, WishlistDto dto)
        {
            var item = await _context.Wishlists.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            item.UserId = dto.UserId;
            item.GameId = dto.GameId;
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Wishlists.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            _context.Wishlists.Remove(item);
            await _context.SaveChangesAsync();
            return Ok("Silindi");
        }
    }
}