using Microsoft.EntityFrameworkCore;

namespace TicketLibrary;

public class SQLiteDBContext : DbContext
{
    public DbSet<Departamento> Departamentos { get; set; }
    public DbSet<Empleado> Empleados { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Datasource=./db/tickets.db");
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
                  .WithOne(j => j.Departamento)
                  .HasForeignKey<Departamento>(d => d.JefeId);
            });

        base.OnModelCreating(modelBuilder);
    }
}
