using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaMandados.API.Data;
using SistemaMandados.API.Models;
using SistemaMandados.API.Models.DTOs;
using static SistemaMandados.API.Controllers.MotorizadosController;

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
                .Include(m => m.Cliente)
               .Select(m => new MandadoDto
               {
                   ID = m.ID,
                   ClienteID = m.ClienteID,
                   Direccion = m.Direccion,
                   Concepto = m.Concepto,
                   Precio = m.Precio,
                   CostoMandado = m.CostoMandado,
                   FechaMandado = m.FechaMandado,
                   Estado = m.Estado,
                   Cliente = m.Cliente != null ? new ClienteDto
                   {
                       ID = m.Cliente.ID,
                       Nombre = m.Cliente.Nombre,
                       Telefono = m.Cliente.Telefono,
                       Observaciones = m.Cliente.Observaciones
                   } : null,
                   Motorizado = m.Motorizado != null ? new MotorizadoDto
                   {
                       Id = m.Motorizado.Id,
                       Nombre = m.Motorizado.Nombre
                   } : null,
                   Moto = m.Moto != null ? new MotoDto
                   {
                       Id = m.Moto.Id,
                       Chasis = m.Moto.Chasis,
                       Color = m.Moto.Color
                   } : null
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
                .Include(m => m.Cliente)
                .Where(m => m.ID == id)
                .Select(m => new MandadoDto
                {
                    ID = m.ID,
                    ClienteID = m.ClienteID,
                    Direccion = m.Direccion,
                    Concepto = m.Concepto,
                    Precio = m.Precio,
                    CostoMandado = m.CostoMandado,
                    FechaMandado = m.FechaMandado,
                    Estado = m.Estado,
                    Cliente = m.Cliente != null ? new ClienteDto
                    {
                        ID = m.Cliente.ID,
                        Nombre = m.Cliente.Nombre,
                        Telefono = m.Cliente.Telefono,
                        Observaciones = m.Cliente.Observaciones
                    } : null,
                    Motorizado = m.Motorizado != null ? new MotorizadoDto
                    {
                        Id = m.Motorizado.Id,
                        Nombre = m.Motorizado.Nombre
                    } : null,
                    Moto = m.Moto != null ? new MotoDto
                    {
                        Id = m.Moto.Id,
                        Chasis = m.Moto.Chasis,
                        Color = m.Moto.Color
                    } : null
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
                Destino = dto.Destino,
                Direccion = dto.Direccion,
                Concepto = dto.Concepto,
                Precio = dto.Precio,
                CostoMandado = dto.CostoMandado,
                ClienteID = dto.ClienteID,
                IDMotorizado = dto.IDMotorizado,
                IDMoto = dto.IDMoto,
                FechaMandado = DateTime.Now,
                Estado = "Pendiente"
            };

            _context.Mandados.Add(mandado);
            await _context.SaveChangesAsync();

            return Ok(mandado);
        }


        // PUT: api/Mandados/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMotorizado(int id, MandadoDto dto)
        {
            var mandado = await _context.Mandados.FindAsync(id);
            if (mandado == null) return NotFound();

            mandado.ClienteID = dto.ClienteID;
            mandado.Direccion = dto.Direccion;      
            mandado.Concepto = dto.Concepto;
            mandado.Precio = dto.Precio;
            mandado.IDMotorizado = dto.Motorizado?.Id;
            mandado.CostoMandado = dto.CostoMandado;
            mandado.FechaMandado = dto.FechaMandado;
            mandado.Destino = dto.Destino;



            await _context.SaveChangesAsync();
            return Ok(mandado);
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





}
