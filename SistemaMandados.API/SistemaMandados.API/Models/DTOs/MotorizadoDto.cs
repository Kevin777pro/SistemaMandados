namespace SistemaMandados.API.Models.DTOs
{
    public class CrearMotorizadoDto
    {
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Estado { get; set; } = "Activo";
    }

    public class MotorizadoDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Estado { get; set; }
    }
}
