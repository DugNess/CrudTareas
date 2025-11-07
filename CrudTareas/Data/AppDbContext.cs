using CrudTareas.Models;
using Microsoft.EntityFrameworkCore;

namespace CrudTareas.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Tarea> Tareas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Docente> Docentes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relación Usuario-Docente
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Docente)
                .WithMany(d => d.Usuarios)
                .HasForeignKey(u => u.DocenteId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
