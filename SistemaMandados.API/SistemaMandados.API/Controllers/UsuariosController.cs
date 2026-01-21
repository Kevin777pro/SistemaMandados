using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using SistemaMandados.API.Data;
using SistemaMandados.API.Models;


namespace SistemaMandados.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly SistemaMandadosContext _context;

        public UsuariosController(SistemaMandadosContext context)
        {
            _context = context;
        }

        // GET: api/Usuarios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsuarioDto>>> GetUsuarios()
        {
            return await _context.Usuarios
                .Select(u => new UsuarioDto
                {
                    ID = u.ID,
                    NombreUsuario = u.NombreUsuario,
                    Rol = u.Rol,
                    Telefono = u.Telefono,
                    Cedula = u.Cedula,
                    Estado = u.Estado
                })
                .ToListAsync();
        }


        // GET: api/Usuarios/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Usuario>> GetUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();

            // No devolver PasswordHash
            return Ok(new
            {
                usuario.ID,
                usuario.NombreUsuario,
                usuario.Rol,
                usuario.Telefono,
                usuario.Cedula,
                usuario.Estado
            });
        }

        // POST: api/Usuarios
        private readonly PasswordHasher<Usuario> _passwordHasher = new();

        [HttpPost]
        public async Task<IActionResult> CrearUsuario(CrearUsuarioDto dto)
        {
            var usuario = new Usuario
            {
                NombreUsuario = dto.NombreUsuario,
                Rol = dto.Rol,
                Telefono = dto.Telefono,
                Cedula = dto.Cedula,
                Estado = true
            };

            usuario.PasswordHash = _passwordHasher.HashPassword(usuario, dto.Password);

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return Ok();
        }


        // PUT: api/Usuarios/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUsuario(int id, EditarUsuarioDto dto)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                return NotFound();

            usuario.NombreUsuario = dto.NombreUsuario;
            usuario.Rol = dto.Rol;
            usuario.Telefono = dto.Telefono;
            usuario.Cedula = dto.Cedula;
            usuario.Estado = dto.Estado;

            // Solo si escribió una nueva contraseña
            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                usuario.PasswordHash = _passwordHasher.HashPassword(usuario, dto.Password);
            }

            await _context.SaveChangesAsync();
            return Ok(usuario);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUsuario(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
            return Ok();
        }


        // POST: api/Usuarios/login
        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            var usuario = _context.Usuarios
                .FirstOrDefault(u => u.NombreUsuario == dto.NombreUsuario);

            if (usuario == null)
                return Unauthorized("Usuario no existe");

            var resultado = _passwordHasher.VerifyHashedPassword(
                usuario,
                usuario.PasswordHash,
                dto.Password
            );

            if (resultado == PasswordVerificationResult.Failed)
                return Unauthorized("Contraseña incorrecta");

            return Ok("Login correcto");
        }

    }

    // DTO para login
    public class LoginDto
    {
        public string NombreUsuario { get; set; }
        public string Password { get; set; }
    }

    public class EditarUsuarioDto
    {
        public string NombreUsuario { get; set; }
        public string Password { get; set; } // texto plano solo para edición
        public string Rol { get; set; }
        public string Telefono { get; set; }
        public string Cedula { get; set; }
        public bool Estado { get; set; }
    }
}
