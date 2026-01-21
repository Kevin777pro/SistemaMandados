using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaMandados.API.Data;
using SistemaMandados.API.Models;

namespace SistemaMandados.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MandadosController : ControllerBase
    {
        private readonly SistemaMandadosContext _context;

        public MandadosController(SistemaMandadosContext context)
        {
            _context = context;
        }

        // GET: api/Mandados
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MandadoDto>>> GetMandados()
        {
            var mandados = await _context.Mandados
                .Include(m => m.Motorizado)
                .Include(m => m.Moto)
                .Select(m => new MandadoDto
                {
                    ID = m.ID,
                    NombreCliente = m.NombreCliente,
                    Direccion = m.Direccion,
                    Concepto = m.Concepto,
                    Precio = m.Precio,
                    Estado = m.Estado,
                    Motorizado = m.Motorizado != null ? new MotorizadoDto { IDMotorizado = m.Motorizado.Id, Nombre = m.Motorizado.Nombre } : null,
                    Moto = m.Moto != null ? new MotoDto { IDMoto = m.Moto.Id, Chasis = m.Moto.Chasis, Color = m.Moto.Color } : null
                })
                .ToListAsync();

            return mandados;
        }

        // GET: api/Mandados/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MandadoDto>> GetMandado(int id)
        {
            var mandado = await _context.Mandados
                .Include(m => m.Motorizado)
                .Include(m => m.Moto)
                .Where(m => m.ID == id)
                .Select(m => new MandadoDto
                {
                    ID = m.ID,
                    NombreCliente = m.NombreCliente,
                    Direccion = m.Direccion,
                    Concepto = m.Concepto,
                    Precio = m.Precio,
                    Estado = m.Estado,
                    Motorizado = m.Motorizado != null ? new MotorizadoDto { IDMotorizado = m.Motorizado.Id, Nombre = m.Motorizado.Nombre } : null,
                    Moto = m.Moto != null ? new MotoDto { IDMoto = m.Moto.Id, Chasis = m.Moto.Chasis, Color = m.Moto.Color } : null
                })
                .FirstOrDefaultAsync();

            if (mandado == null)
            {
                return NotFound();
            }

            return mandado;
        }

        [HttpPost]
        public async Task<IActionResult> PostMandado(CrearMandadoDto dto)
        {
            var mandado = new Mandado
            {
                NombreCliente = dto.NombreCliente,
                Direccion = dto.Direccion,
                Concepto = dto.Concepto,
                Precio = dto.Precio,
                IDMotorizado = dto.IDMotorizado,
                IDMoto = dto.IDMoto,
                Estado = "Pendiente"
            };

            _context.Mandados.Add(mandado);
            await _context.SaveChangesAsync();

            return Ok(mandado);
        }

        // PUT: api/Mandados/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMandado(int id, Mandado mandado)
        {
            if (id != mandado.ID)
            {
                return BadRequest();
            }

            _context.Entry(mandado).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MandadoExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/Mandados/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMandado(int id)
        {
            var mandado = await _context.Mandados.FindAsync(id);
            if (mandado == null)
            {
                return NotFound();
            }

            _context.Mandados.Remove(mandado);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MandadoExists(int id)
        {
            return _context.Mandados.Any(e => e.ID == id);
        }
    }

    // DTOs para enviar solo la info necesaria a Blazor

    public class CrearMandadoDto
    {
        public string NombreCliente { get; set; }
        public string Direccion { get; set; }
        public string Concepto { get; set; }
        public decimal Precio { get; set; }
        public int? IDMotorizado { get; set; }
        public int? IDMoto { get; set; }
    }
    public class MandadoDto
    {
        public int ID { get; set; }
        public string NombreCliente { get; set; }
        public string Direccion { get; set; }
        public string Concepto { get; set; }
        public decimal Precio { get; set; }
        public string Estado { get; set; }
        public MotorizadoDto Motorizado { get; set; }
        public MotoDto Moto { get; set; }
    }

    public class MotorizadoDto
    {
        public int IDMotorizado { get; set; }
        public string Nombre { get; set; }
    }

    public class MotoDto
    {
        public int IDMoto { get; set; }
        public string Chasis { get; set; }
        public string Color { get; set; }
    }
}
