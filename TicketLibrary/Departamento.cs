namespace TicketLibrary;

public class Departamento
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public Empleado Jefe { get; set; }
}
