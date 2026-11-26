namespace TicketLibrary;

public class Ticket
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }

    public int QuienRegistraId { get; set; }
    public Empleado QuienRegistra { get; set; } = null!;

    public int QuienSolicitaId { get; set; }
    public Empleado QuienSolicita { get; set; } = null!;

    public int AreaDeSolicitudId { get; set; }
    public Departamento AreaDeSolicitud { get; set; } = null!;

    public string Solicitud { get; set; } = String.Empty;

    public int? QuienAtiendeId { get; set; }
    public Empleado? QuienAtiende { get; set; }
    public DateTime? FechaDeAtencion { get; set; }

    public string Resultado { get; set; } = String.Empty;
    public bool EstaResuelto { get; set; }
}
