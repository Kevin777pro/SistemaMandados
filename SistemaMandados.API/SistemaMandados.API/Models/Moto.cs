namespace SistemaMandados.API.Models
{
    public class Moto
    {
        public int Id { get; set; }
        public string Chasis { get; set; }
        public string Color { get; set; }
        public decimal KilometrajeActual { get; set; }
        public string Estado { get;set; }
        public string Placa { get; set; } // nuevos
        public string Marca { get; set; } //nuevos
        public string Modelo { get; set; } //nuevos
        public List<Mandado> Mandados { get; set; }  // Opcional
    }
}
