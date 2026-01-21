using Microsoft.EntityFrameworkCore;
using SistemaMandados.API.Models;

namespace SistemaMandados.API.Data
{
    public class SistemaMandadosContext : DbContext
    {
        public SistemaMandadosContext(DbContextOptions<SistemaMandadosContext> options)
            : base(options)
        {
        }

        public DbSet<Mandado> Mandados { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Motorizado> Motorizados { get; set; }
        public DbSet<Moto> Motos { get; set; }
        public DbSet<Depreciacion> Depreciaciones { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        // Aquí configuramos las relaciones
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relación Mandado → Motorizado
            modelBuilder.Entity<Mandado>()
                .HasOne(m => m.Motorizado)
                .WithMany(mo => mo.Mandados)
                .HasForeignKey(m => m.IDMotorizado)
                .OnDelete(DeleteBehavior.SetNull);

            // Relación Mandado → Moto
            modelBuilder.Entity<Mandado>()
                .HasOne(m => m.Moto)
                .WithMany(mo => mo.Mandados)
                .HasForeignKey(m => m.IDMoto)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
