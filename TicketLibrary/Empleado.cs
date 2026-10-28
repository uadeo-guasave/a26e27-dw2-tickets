using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketLibrary;

[Table("Empleados")]
public class Empleado
{
    [Key]
    public int Id { get; set; }

    [MaxLength(50), Required]
    public string Nombres { get; set; } = String.Empty;
    
    [MaxLength(50), Required]
    public string Apellidos { get; set; } = String.Empty;

    [MaxLength(13), Required]
    public string Rfc { get; set; } = String.Empty;

    [Required]
    public DateOnly FechaDeIngreso { get; set; }

    [Required, ForeignKey("FK_Empleado_Departamento_Id")]
    public int DepartamentoId { get; set; }

    
    // Navegaciones; EFCore
    [NotMapped]
    public Departamento Departamento { get; set; }
}
