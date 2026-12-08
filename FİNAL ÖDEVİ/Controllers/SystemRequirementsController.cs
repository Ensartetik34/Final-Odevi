using FİNAL_ÖDEVİ.Data;
using FİNAL_ÖDEVİ.DTOs;
using FİNAL_ÖDEVİ.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FİNAL_ÖDEVİ.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SystemRequirementsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SystemRequirementsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.SystemRequirements.Include(x => x.Game).ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create(SystemRequirementDto dto)
        {
            var item = new SystemRequirement
            {
                OS = dto.OS,
                Processor = dto.Processor,
                RAM = dto.RAM,
                GraphicsCard = dto.GraphicsCard,
                GameId = dto.GameId
            };
            _context.SystemRequirements.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, SystemRequirementDto dto)
        {
            var item = await _context.SystemRequirements.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            item.OS = dto.OS;
            item.Processor = dto.Processor;
            item.RAM = dto.RAM;
            item.GraphicsCard = dto.GraphicsCard;
            item.GameId = dto.GameId;
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.SystemRequirements.FindAsync(id);
            if (item == null) return NotFound("Bulunamadı");

            _context.SystemRequirements.Remove(item);
            await _context.SaveChangesAsync();
            return Ok("Silindi");
        }
    }
}