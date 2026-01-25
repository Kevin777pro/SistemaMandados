namespace SistemaMandados.API.Models.DTOs
{
    public class CrearClienteDto
    {
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string? Observaciones { get; set; }
    }

    public class ClienteDto
    {
        public int ID { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string? Observaciones { get; set; }
    }
}