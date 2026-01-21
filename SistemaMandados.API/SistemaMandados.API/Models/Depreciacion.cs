namespace SistemaMandados.API.Models
{
    public class Depreciacion
    {
        public int Id { get; set; }
        public int MotoID { get; set; }
        public DateTime Fecha { get; set; }
        public decimal KmInicial { get; set; }
        public decimal KmFinal { get; set; }
        public decimal DepreciacionDiaria { get;set; }
    }
}
