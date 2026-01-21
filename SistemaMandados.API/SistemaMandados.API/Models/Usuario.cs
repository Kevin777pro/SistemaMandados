namespace SistemaMandados.API.Models
{
    public class Usuario
    {
        public int ID { get; set; }
        public string NombreUsuario { get; set; }
        public string PasswordHash { get; set; } // aquí se guarda el hash
        public string Rol { get; set; }
        public string Telefono { get; set; }
        public string Cedula { get; set; }
        public bool Estado { get; set; } = true;
    }
    public class UsuarioDto
    {
        public int ID { get; set; }
        public string NombreUsuario { get; set; }
        public string Rol { get; set; }
        public string Telefono { get; set; }
        public string Cedula { get; set; }
        public bool Estado { get; set; }
    }

    public class CrearUsuarioDto
    {
        public string NombreUsuario { get; set; }
        public string Password { get; set; }   // texto plano solo aquí
        public string Rol { get; set; }
        public string Telefono { get; set; }
        public string Cedula { get; set; }
    }
}
