using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaMandados.API.Data;
using SistemaMandados.API.Models;
using static SistemaMandados.API.Controllers.MotosController;

namespace SistemaMandados.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MotorizadosController : ControllerBase
    {
        private readonly SistemaMandadosContext _context;

        public MotorizadosController(SistemaMandadosContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Motorizado>>> GetMotorizados()
        {
            return await _context.Motorizados.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Motorizado>> GetMotorizado(int id)
        {
            var motorizado = await _context.Motorizados.Include(m => m.Id).FirstOrDefaultAsync(m => m.Id == id);
            if (motorizado == null) return NotFound();
            return motorizado;
        }


        [HttpPost]
        public async Task<IActionResult> PostMotorizado(CrearMotorizadoDto dto)
        {
            var motorizado = new Motorizado
            {
                Nombre = dto.Nombre,
                Telefono = dto.Telefono,
                Estado = dto.Estado
           
            };

            _context.Motorizados.Add(motorizado);
            await _context.SaveChangesAsync();

            return Ok(motorizado);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> PutMotorizado(int id, CrearMotorizadoDto dto)
        {
            var motorizado = await _context.Motorizados.FindAsync(id);
            if (motorizado == null) return NotFound();

            motorizado.Nombre = dto.Nombre;
            motorizado.Telefono = dto.Telefono;     
            motorizado.Estado = dto.Estado;
          

            await _context.SaveChangesAsync();
            return Ok(motorizado);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMotorizado(int id)
        {
            var motorizado = await _context.Motorizados.FindAsync(id);
            if (motorizado == null) return NotFound();
            _context.Motorizados.Remove(motorizado);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        public class CrearMotorizadoDto
        {

            public int Id { get; set; }
            public string Nombre { get; set; }
            public string Telefono { get; set; }
            public string Estado { get; set; }
        }
    }
}
