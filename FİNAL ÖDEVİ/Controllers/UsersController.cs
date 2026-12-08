using FİNAL_ÖDEVİ.Data;
using FİNAL_ÖDEVİ.DTOs;
using FİNAL_ÖDEVİ.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FİNAL_ÖDEVİ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _context.Users.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Create(UserDto dto)
        {
            var item = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                Password = dto.Password
            };
            _context.Users.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UserDto dto)
        {
            var item = await _context.Users.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            item.Username = dto.Username;
            item.Email = dto.Email;
            item.Password = dto.Password;
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Users.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            _context.Users.Remove(item);
            await _context.SaveChangesAsync();
            return Ok("Silindi");
        }
    }
}