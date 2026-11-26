using Microsoft.EntityFrameworkCore;

namespace TicketLibrary;

public class SQLiteDBContext : DbContext
{
    public DbSet<Departamento> Departamentos { get; set; }
    public DbSet<Empleado> Empleados { get; set; }
    public DbSet<Ticket> Tickets { get; set; }

    public SQLiteDBContext(){}

    public SQLiteDBContext(DbContextOptions<SQLiteDBContext> options) : base(options) {}

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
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

        // Configuración de Tickets
        modelBuilder.Entity<Ticket>(t =>
            {
                t.HasOne(x => x.QuienRegistra).WithMany()
                 .HasForeignKey(x => x.QuienRegistraId).OnDelete(DeleteBehavior.Restrict);
                t.HasOne(x => x.QuienSolicita).WithMany()
                 .HasForeignKey(x => x.QuienSolicitaId).OnDelete(DeleteBehavior.Restrict);
                t.HasOne(x => x.QuienAtiende).WithMany()
                 .HasForeignKey(x => x.QuienAtiendeId).OnDelete(DeleteBehavior.Restrict);
                t.HasOne(x => x.AreaDeSolicitud).WithMany()
                 .HasForeignKey(x => x.AreaDeSolicitudId).OnDelete(DeleteBehavior.Restrict);
            });

        base.OnModelCreating(modelBuilder);
    }
}
