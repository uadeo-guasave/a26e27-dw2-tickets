using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using TicketLibrary;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<SQLiteDBContext>(o => o.UseSqlite("Data Source=tickets.db"));
builder.Services.AddControllers();

var app = builder.Build();

// Crea la base de datos si no existe y carga departamentos iniciales
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SQLiteDBContext>();
    db.Database.EnsureCreated();
    if (!db.Departamentos.Any())
    {
        db.Departamentos.AddRange(
        new Departamento { Nombre = "Sistemas" },
        new Departamento { Nombre = "Compras" },
        new Departamento { Nombre = "Recursos Humanos" });
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// app.UseHttpsRedirection();
app.MapControllers();

app.Run();


