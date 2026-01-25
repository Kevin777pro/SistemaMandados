namespace SistemaMandados.API.Models.DTOs
{
    public class CrearMotoDto
    {
        public string Chasis { get; set; }
        public string Color { get; set; }
        public decimal KilometrajeActual { get; set; }
        public string Estado { get; set; }
        public string Placa { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
    }

    public class MotoDto
    {
        public int Id { get; set; }
        public string Chasis { get; set; }
        public string Color { get; set; }
        public string Estado { get; set; }
        public string Placa { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }
    }
}
