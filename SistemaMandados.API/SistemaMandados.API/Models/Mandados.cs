namespace SistemaMandados.API.Models
{
    public class Mandado
    {
        public int ID { get; set; }
        public string NombreCliente { get; set; }
        public string Direccion { get; set; }
        public string Concepto { get; set; }
        public decimal Precio { get; set; }

        public int? IDMotorizado { get; set; }       // FK
        public Motorizado Motorizado { get; set; }  // propiedad de navegación

        public int? IDMoto { get; set; }            // FK
        public Moto Moto { get; set; }              // propiedad de navegación

        public string Estado { get; set; } = "Pendiente";
    }
}
