namespace SistemaMandados.API.Models.DTOs
{
    public class CrearMandadoDto
    {
        public string Destino { get; set; }
        public string? Direccion { get; set; }
        public string Concepto { get; set; }
        public decimal Precio { get; set; }
        public decimal CostoMandado { get; set; }
        public int? ClienteID { get; set; }
        public int? IDMotorizado { get; set; }
        public int? IDMoto { get; set; }
    }

    public class MandadoDto
    {
        public int ID { get; set; }

        // IDs para facilitar la edición desde el front
        public int? ClienteID { get; set; }
        public int? IDMotorizado { get; set; }
        public int? IDMoto { get; set; }

        public string Destino { get; set; }
        public string? Direccion { get; set; }
        public string Concepto { get; set; }
        public decimal Precio { get; set; }
        public decimal CostoMandado { get; set; }
        public DateTime FechaMandado { get; set; }
        public string Estado { get; set; }

        // Relación con otros DTOs para mostrar info completa
        public ClienteDto? Cliente { get; set; }
        public MotorizadoDto? Motorizado { get; set; }
        public MotoDto? Moto { get; set; }
    }
}
