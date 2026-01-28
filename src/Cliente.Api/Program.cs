var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://0.0.0.0:82");

var app = builder.Build();

var clientes = new List<Cliente>
{
    new(1, "1712345678", "Juan Perez", "0999999999"),
    new(2, "0912345678", "Maria Garcia", "0988888888")
};

app.MapGet("/clientes", () => clientes);
app.MapGet("/clientes/{id:int}", (int id) =>
{
    var c = clientes.FirstOrDefault(x => x.Id == id);
    return c is null ? Results.NotFound() : Results.Ok(c);
});

app.MapPost("/clientes", (Cliente c) =>
{
    var nextId = clientes.Count == 0 ? 1 : clientes.Max(x => x.Id) + 1;
    var created = c with { Id = nextId };
    clientes.Add(created);
    return Results.Created($"/clientes/{created.Id}", created);
});

app.Run();

public record Cliente(int Id, string Cedula, string Nombre, string Telefono);
