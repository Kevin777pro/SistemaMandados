using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaMandados.API.Data;
using SistemaMandados.API.Models;

namespace SistemaMandados.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepreciacionesController : ControllerBase
    {
        private readonly SistemaMandadosContext _context;

        public DepreciacionesController(SistemaMandadosContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Depreciacion>>> GetDepreciaciones()
        {
            return await _context.Depreciaciones.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Depreciacion>> GetDepreciacion(int id)
        {
            var dep = await _context.Depreciaciones.Include(d => d.MotoID).FirstOrDefaultAsync(d => d.Id == id);
            if (dep == null) return NotFound();
            return dep;
        }

        [HttpPost]
        public async Task<ActionResult<Depreciacion>> PostDepreciacion(Depreciacion dep)
        {
            _context.Depreciaciones.Add(dep);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetDepreciacion), new { id = dep.Id }, dep);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutDepreciacion(int id, Depreciacion dep)
        {
            if (id != dep.Id) return BadRequest();
            _context.Entry(dep).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Depreciaciones.Any(e => e.Id == id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDepreciacion(int id)
        {
            var dep = await _context.Depreciaciones.FindAsync(id);
            if (dep == null) return NotFound();
            _context.Depreciaciones.Remove(dep);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
