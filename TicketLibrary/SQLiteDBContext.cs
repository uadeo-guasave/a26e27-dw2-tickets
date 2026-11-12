using Microsoft.EntityFrameworkCore;

namespace TicketLibrary;

public class SQLiteDBContext : DbContext
{
    public DbSet<Departamento> Departamentos { get; set; }
    public DbSet<Empleado> Empleados { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Datasource=tickets.db");
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // FLUENT Code
        // Configuración de Departamentos
        modelBuilder.Entity<Departamento>(dp =>
            {
                dp.HasIndex(d => d.Nombre).IsUnique();

                dp.HasOne(d => d.Jefe)
                  .WithMany()
                  .HasForeignKey(d => d.JefeId)
                  .OnDelete(DeleteBehavior.Restrict);

                dp.HasMany(d => d.Empleados)
                  .WithOne(e => e.Departamento)
                  .HasForeignKey(e => e.DepartamentoId)
                  .OnDelete(DeleteBehavior.Restrict);
            });

        base.OnModelCreating(modelBuilder);
    }
}
