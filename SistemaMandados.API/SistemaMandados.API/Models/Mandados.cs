namespace SistemaMandados.API.Models
{
    public class Mandado
    {
        public int ID { get; set; }

        public int? ClienteID { get; set; }
        public Cliente Cliente { get; set; }

        public string Concepto { get; set; }
        public string Destino { get; set; }
        public string? Direccion { get; set; }

        public decimal CostoMandado { get; set; }
        public decimal Precio { get; set; }

        public DateTime FechaMandado { get; set; }

        public int? IDMotorizado { get; set; }
        public Motorizado Motorizado { get; set; }

        public int? IDMoto { get; set; }
        public Moto Moto { get; set; }

        public string Estado { get; set; } = "Pendiente";
    }



}
