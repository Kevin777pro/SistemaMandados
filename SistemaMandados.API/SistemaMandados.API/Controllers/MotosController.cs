using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaMandados.API.Data;
using SistemaMandados.API.Models;
using static SistemaMandados.API.Controllers.MotorizadosController;

namespace SistemaMandados.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MotosController : ControllerBase
    {
        private readonly SistemaMandadosContext _context;

        public MotosController(SistemaMandadosContext context)
        {
            _context = context;
        }

        // GET: api/Moto
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Moto>>> GetMotos()
        {
            return await _context.Motos.ToListAsync();
        }

        // GET: api/Moto/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Moto>> GetMoto(int id)
        {
            var moto = await _context.Motos.FindAsync(id);

            if (moto == null)
            {
                return NotFound();
            }

            return moto;
        }



        [HttpPut("{id}")]
        public async Task<IActionResult> PutMoto(int id, CrearMotoDto dto)
        {
            var moto = await _context.Motos.FindAsync(id);
            if (moto == null) return NotFound();

            moto.Chasis = dto.Chasis;
            moto.Color = dto.Color;
            moto.KilometrajeActual = dto.KilometrajeActual;
            moto.Estado = dto.Estado;
            moto.Placa = dto.Placa;
            moto.Marca = dto.Marca;
            moto.Modelo = dto.Modelo;

            await _context.SaveChangesAsync();
            return Ok(moto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMoto(int id)
        {
            var moto = await _context.Motos.FindAsync(id);
            if (moto == null) return NotFound();

            _context.Motos.Remove(moto);
            await _context.SaveChangesAsync();
            return Ok();
        }
        [HttpPost]
        public async Task<IActionResult> PostMoto([FromBody] CrearMotoDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var moto = new Moto
            {

                Chasis = dto.Chasis,
                Color = dto.Color,
                KilometrajeActual = dto.KilometrajeActual,
                Estado = dto.Estado,
                Placa = dto.Placa,
                Marca = dto.Marca,
                Modelo = dto.Modelo
            };

            _context.Motos.Add(moto);
            await _context.SaveChangesAsync();

            return Ok(moto);
        }
        public class CrearMotoDto
        {
            public int Id { get; set; }
            public string Chasis { get; set; }
            public string Color { get; set; }
            public decimal KilometrajeActual { get; set; }
            public string Estado { get; set; }
            public string Placa { get; set; }
            public string Marca { get; set; }
            public string Modelo { get; set; }
        }
    }
}
