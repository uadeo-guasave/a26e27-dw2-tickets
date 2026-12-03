namespace TicketAPI.Dtos;

public record EmpleadoNuevo(string Nombres, string Apellidos, string Rfc,
DateOnly FechaDeIngreso, int DepartamentoId);

public record EmpleadoLista(int Id, string Nombres, string Apellidos, string Rfc,
DateOnly FechaDeIngreso, string Departamento);