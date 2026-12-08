using FİNAL_ÖDEVİ.Data;
using FİNAL_ÖDEVİ.DTOs;
using FİNAL_ÖDEVİ.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FİNAL_ÖDEVİ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserLibrariesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserLibrariesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.UserLibraries
                .Include(x => x.User)
                .Include(x => x.Game)
                .ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create(UserLibraryDto dto)
        {
            var item = new UserLibrary
            {
                PlayTimeHours = dto.PlayTimeHours,
                Status = dto.Status,
                UserId = dto.UserId,
                GameId = dto.GameId
            };
            _context.UserLibraries.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UserLibraryDto dto)
        {
            var item = await _context.UserLibraries.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            item.PlayTimeHours = dto.PlayTimeHours;
            item.Status = dto.Status;
            item.UserId = dto.UserId;
            item.GameId = dto.GameId;
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.UserLibraries.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            _context.UserLibraries.Remove(item);
            await _context.SaveChangesAsync();
            return Ok("Silindi");
        }
    }
}