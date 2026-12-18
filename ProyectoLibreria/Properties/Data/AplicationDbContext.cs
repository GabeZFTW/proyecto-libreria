using Microsoft.EntityFrameworkCore;
using ProyectoLibreria.Models;

namespace ProyectoLibreria.Data
{
    public class AplicationDbContext : DbContext
    {
        public AplicationDbContext(DbContextOptions<AplicationDbContext> options) : base(options) { }

        public DbSet<Libro> Libros { get; set; }
        public DbSet<Transaccion> Transacciones { get; set; } // <--- Cambiado Trassacion por Transaccion
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Resena> Resenas { get; set; }
        public DbSet<Deseo> Deseos { get; set; }
        public DbSet<AvisoDisponibilidad> AvisosDisponibilidad { get; set; }
        public DbSet<VistaLibro> VistasLibros { get; set; }
        public DbSet<PreferenciaLectura> PreferenciasLectura { get; set; }
        public DbSet<PerfilLecturaLibro> PerfilLecturaLibros { get; set; }
    }
}
