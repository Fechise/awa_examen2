var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://0.0.0.0:83");

var app = builder.Build();

var empleados = new List<Empleado>
{
    new(1, "0102030405", "Ana Torres", "Contabilidad"),
    new(2, "1112131415", "Luis Mena", "Sistemas")
};

app.MapGet("/empleados", () => empleados);

app.MapGet("/empleados/{id:int}", (int id) =>
{
    var e = empleados.FirstOrDefault(x => x.Id == id);
    return e is null ? Results.NotFound() : Results.Ok(e);
});

app.MapPost("/empleados", (Empleado e) =>
{
    var nextId = empleados.Count == 0 ? 1 : empleados.Max(x => x.Id) + 1;
    var created = e with { Id = nextId };
    empleados.Add(created);
    return Results.Created($"/empleados/{created.Id}", created);
});

app.Run();

public record Empleado(int Id, string Cedula, string Nombre, string Area);
