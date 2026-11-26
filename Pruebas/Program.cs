using Microsoft.EntityFrameworkCore;
using TicketLibrary;

using var db = new SQLiteDBContext();
db.Database.EnsureDeleted();
db.Database.EnsureCreated();

// 1) Departamentos, todavía sin jefe
var sistemas = new Departamento { Nombre = "Sistemas" };
var compras = new Departamento { Nombre = "Compras" };
var rh = new Departamento { Nombre = "Recursos Humanos" };
db.Departamentos.AddRange(sistemas, compras, rh);
db.SaveChanges();

// 2) Empleados
var ana = new Empleado { Nombres = "Ana", Apellidos = "López Rivas", Rfc = "LORA900101AB1", FechaDeIngreso = new DateOnly(2015, 3, 2), DepartamentoId = sistemas.Id };
var luis = new Empleado { Nombres = "Luis", Apellidos = "Pérez Soto", Rfc = "PESL850505CD2", FechaDeIngreso = new DateOnly(2018, 8, 1), DepartamentoId = sistemas.Id };
var marta = new Empleado { Nombres = "Marta", Apellidos = "Gómez Ibarra", Rfc = "GOIM880712EF3", FechaDeIngreso = new DateOnly(2012, 1, 16), DepartamentoId = compras.Id };
var jorge = new Empleado { Nombres = "Jorge", Apellidos = "Ruiz León", Rfc = "RULJ920320GH4", FechaDeIngreso = new DateOnly(2020, 6, 8), DepartamentoId = compras.Id };
var sofia = new Empleado { Nombres = "Sofía", Apellidos = "Cota Núñez", Rfc = "CONS950914IJ5", FechaDeIngreso = new DateOnly(2016, 10, 3), DepartamentoId = rh.Id };
var carlos = new Empleado { Nombres = "Carlos", Apellidos = "Armenta Lara", Rfc = "AELC870228KL6", FechaDeIngreso = new DateOnly(2022, 2, 21), DepartamentoId = rh.Id };
db.Empleados.AddRange(ana, luis, marta, jorge, sofia, carlos);
db.SaveChanges();

// 3) Jefes
sistemas.JefeId = ana.Id;
compras.JefeId = marta.Id;
rh.JefeId = sofia.Id;
db.SaveChanges();

// 4) Tickets: 8 (5 resueltos, 3 pendientes)
db.Tickets.AddRange(
    new Ticket { Fecha = new DateTime(2026, 11, 2, 9, 30, 0), QuienRegistraId = sofia.Id, QuienSolicitaId = marta.Id, AreaDeSolicitudId = sistemas.Id, Solicitud = "No hay internet en compras", QuienAtiendeId = luis.Id, FechaDeAtencion = new DateTime(2026, 11, 2, 11, 0, 0), Resultado = "Se reinició el switch", EstaResuelto = true },
    new Ticket { Fecha = new DateTime(2026, 11, 3, 10, 15, 0), QuienRegistraId = carlos.Id, QuienSolicitaId = jorge.Id, AreaDeSolicitudId = sistemas.Id, Solicitud = "Cambiar monitor", QuienAtiendeId = luis.Id, FechaDeAtencion = new DateTime(2026, 11, 4, 9, 0, 0), Resultado = "Monitor reemplazado", EstaResuelto = true },
    new Ticket { Fecha = new DateTime(2026, 11, 4, 8, 45, 0), QuienRegistraId = ana.Id, QuienSolicitaId = sofia.Id, AreaDeSolicitudId = compras.Id, Solicitud = "Cotizar 5 licencias", QuienAtiendeId = jorge.Id, FechaDeAtencion = new DateTime(2026, 11, 5, 12, 0, 0), Resultado = "Cotización enviada", EstaResuelto = true },
    new Ticket { Fecha = new DateTime(2026, 11, 5, 13, 0, 0), QuienRegistraId = luis.Id, QuienSolicitaId = carlos.Id, AreaDeSolicitudId = rh.Id, Solicitud = "Actualizar expediente", QuienAtiendeId = sofia.Id, FechaDeAtencion = new DateTime(2026, 11, 6, 10, 0, 0), Resultado = "Expediente actualizado", EstaResuelto = true },
    new Ticket { Fecha = new DateTime(2026, 11, 6, 9, 0, 0), QuienRegistraId = marta.Id, QuienSolicitaId = marta.Id, AreaDeSolicitudId = sistemas.Id, Solicitud = "Instalar impresora", QuienAtiendeId = ana.Id, FechaDeAtencion = new DateTime(2026, 11, 6, 15, 0, 0), Resultado = "Impresora instalada", EstaResuelto = true },
    new Ticket { Fecha = new DateTime(2026, 11, 9, 10, 0, 0), QuienRegistraId = jorge.Id, QuienSolicitaId = jorge.Id, AreaDeSolicitudId = sistemas.Id, Solicitud = "Correo no sincroniza" },
    new Ticket { Fecha = new DateTime(2026, 11, 10, 11, 30, 0), QuienRegistraId = carlos.Id, QuienSolicitaId = ana.Id, AreaDeSolicitudId = rh.Id, Solicitud = "Constancia laboral" },
    new Ticket { Fecha = new DateTime(2026, 11, 11, 8, 20, 0), QuienRegistraId = sofia.Id, QuienSolicitaId = luis.Id, AreaDeSolicitudId = compras.Id, Solicitud = "Compra de cable de red" }
);
db.SaveChanges();

// 5a) Pendientes
Console.WriteLine("== Pendientes ==");
var pendientes = db.Tickets
    .Include(t => t.QuienSolicita)
    .Include(t => t.AreaDeSolicitud)
    .Where(t => !t.EstaResuelto)
    .OrderBy(t => t.Fecha);
foreach (var t in pendientes)
    Console.WriteLine($"#{t.Id} {t.Fecha:d} {t.AreaDeSolicitud.Nombre} - {t.QuienSolicita.Nombres}: {t.Solicitud}");

// 5b) Tickets por departamento
Console.WriteLine("== Por departamento ==");
var porDepto = db.Tickets
    .GroupBy(t => t.AreaDeSolicitud.Nombre)
    .Select(g => new { Departamento = g.Key, Total = g.Count() });
foreach (var x in porDepto) Console.WriteLine($"{x.Departamento}: {x.Total}");

// 5c) Empleados de Sistemas por antigüedad
Console.WriteLine("== Empleados de Sistemas ==");
var empSistemas = db.Empleados
    .Where(e => e.Departamento.Nombre == "Sistemas")
    .OrderBy(e => e.FechaDeIngreso);
foreach (var e in empSistemas) Console.WriteLine($"{e.Nombres} {e.Apellidos} ({e.FechaDeIngreso})");

// 5d) Atendidos por empleado
Console.WriteLine("== Atendidos por empleado ==");
var atendidos = db.Tickets
    .Where(t => t.QuienAtiendeId != null)
    .GroupBy(t => t.QuienAtiende!.Nombres)
    .Select(g => new { Empleado = g.Key, Total = g.Count() })
    .OrderByDescending(x => x.Total);
foreach (var x in atendidos) Console.WriteLine($"{x.Empleado}: {x.Total}");

// 5e) SQL generado
Console.WriteLine("== SQL de 5a ==");
Console.WriteLine(pendientes.ToQueryString());

// 6a) Resolver un ticket pendiente
var abierto = db.Tickets.First(t => !t.EstaResuelto);
abierto.QuienAtiendeId = luis.Id;
abierto.FechaDeAtencion = DateTime.Now;
abierto.Resultado = "Se reconfiguró la cuenta";
abierto.EstaResuelto = true;
db.SaveChanges();
Console.WriteLine($"Pendientes ahora: {db.Tickets.Count(t => !t.EstaResuelto)}");

// 6b) Borrar un empleado con tickets (debe fallar por Restrict)
try
{
    db.Empleados.Remove(db.Empleados.First(e => e.Id == marta.Id));
    db.SaveChanges();
}
catch (DbUpdateException ex)
{
    Console.WriteLine("No se pudo eliminar: " + ex.InnerException?.Message);
    db.ChangeTracker.Clear();
}

// 6c) Borrar un ticket
var ultimo = db.Tickets.OrderBy(t => t.Id).Last();
db.Tickets.Remove(ultimo);
db.SaveChanges();
Console.WriteLine($"Tickets restantes: {db.Tickets.Count()}");
