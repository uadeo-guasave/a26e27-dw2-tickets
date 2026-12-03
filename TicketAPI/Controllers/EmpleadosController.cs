using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TicketAPI.Dtos;
using TicketLibrary;

namespace TicketAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmpleadosController : ControllerBase
{
    private readonly SQLiteDBContext _db;
    public EmpleadosController(SQLiteDBContext db) => _db = db;

    // GET api/empleados
    [HttpGet]
    public async Task<ActionResult<List<EmpleadoLista>>> Get()
    {
        var empleados = await _db.Empleados
        .OrderBy(e => e.Apellidos)
        .Select(e => new EmpleadoLista(e.Id, e.Nombres, e.Apellidos, e.Rfc,
        e.FechaDeIngreso, e.Departamento.Nombre))
        .ToListAsync();
        return Ok(empleados);
    }

    // POST api/empleados
    [HttpPost]
    public async Task<IActionResult> Post(EmpleadoNuevo nuevo)
    {
        if (!await _db.Departamentos.AnyAsync(d => d.Id == nuevo.DepartamentoId))
            return BadRequest(new { error = "El departamento no existe." });
        var empleado = new Empleado
        {
            Nombres = nuevo.Nombres,
            Apellidos = nuevo.Apellidos,
            Rfc = nuevo.Rfc,
            FechaDeIngreso = nuevo.FechaDeIngreso,
            DepartamentoId = nuevo.DepartamentoId
        };
        _db.Empleados.Add(empleado);
        await _db.SaveChangesAsync();
        return Created($"/api/empleados/{empleado.Id}", new { empleado.Id });
    }
}