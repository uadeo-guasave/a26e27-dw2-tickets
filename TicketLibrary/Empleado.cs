namespace TicketLibrary;

public class Empleado
{
    public int Id { get; set; }
    public string Nombres { get; set; }
    public string Apellidos { get; set; }
    public string Rfc { get; set; }
    public DateOnly FechaDeIngreso { get; set; }
}
