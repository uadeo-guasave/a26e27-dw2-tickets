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
        // TODO: aqui nos quedamos

        base.OnModelCreating(modelBuilder);
    }
}
