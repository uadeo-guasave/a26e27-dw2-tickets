using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketLibrary;

[Table("Departamentos")]
public class Departamento
{
    public int Id { get; set; } // EFCore la toma como PK

    [MaxLength(100), Required]
    public string Nombre { get; set; } = String.Empty;

    [Column("EmpleadoId"), ForeignKey("FK_Departamento_Empleado_Id")]
    public int? JefeId { get; set; }


    // Navegaciones; EFCore
    [NotMapped]
    public Empleado? Jefe { get; set; }

    // ORM: Object Relational Mapper
    [NotMapped]
    public List<Empleado> Empleados { get; set; }
    // SELECT E.* FROM Departamentos D JOIN Empleados E ON D.Id = E.DepartamentoId
}
