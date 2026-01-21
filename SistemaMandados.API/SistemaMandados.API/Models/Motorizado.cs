namespace SistemaMandados.API.Models
{
    public class Motorizado
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Estado { get; set; }
        public List<Mandado> Mandados { get; set; }  // Opcional, para relación inversa

    }
}
