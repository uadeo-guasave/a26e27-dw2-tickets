namespace TicketLibrary;

public class Ticket
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public Empleado QuienRegistra { get; set; }
    public Empleado QuienSolicita { get; set; }
    public Departamento AreaDeSolicitud { get; set; }
    public string Solicitud { get; set; } = String.Empty;
    public Empleado QuienAtiende { get; set; }
    public DateTime FechaDeAtención { get; set; }
    public string Resultado { get; set; } = String.Empty;
    public bool EstaResuelto { get; set; }
}
