using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PC2_PIMENTEL_TOVAR.Models;

namespace PC2_PIMENTEL_TOVAR.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Inmueble> Inmuebles { get; set; }
        public DbSet<Visita> Visitas { get; set; }
        public DbSet<Reserva> Reservas { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Inmueble>()
                .HasIndex(i => i.Codigo)
                .IsUnique();

            // Semilla mínima
            builder.Entity<Inmueble>().HasData(
                new Inmueble { Id = 1, Codigo="DEP001", Titulo="Depa céntrico", Tipo=TipoInmueble.Departamento, Ciudad="Lima", Direccion="Av. Principal 123", Dormitorios=3, Banos=2, MetrosCuadrados=90, Precio=120000, Activo=true },
                new Inmueble { Id = 2, Codigo="CASA001", Titulo="Casa de playa", Tipo=TipoInmueble.Casa, Ciudad="Asia", Direccion="Av. Mar 500", Dormitorios=4, Banos=3, MetrosCuadrados=150, Precio=250000, Activo=true },
                new Inmueble { Id = 3, Codigo="OFI001", Titulo="Oficina moderna", Tipo=TipoInmueble.Oficina, Ciudad="Miraflores", Direccion="Calle 45", Dormitorios=0, Banos=2, MetrosCuadrados=80, Precio=180000, Activo=true }
            );
        }
    }
}

