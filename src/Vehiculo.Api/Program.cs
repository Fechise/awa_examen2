var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://0.0.0.0:81");

var app = builder.Build();

var vehiculos = new List<Vehiculo>
{
    new(1, "PBC-1234", "Pichincha"),
    new(2, "ABC-9999", "Guayas")
};

app.MapGet("/vehiculos", () => vehiculos);
app.MapGet("/vehiculos/{id:int}", (int id) =>
{
    var v = vehiculos.FirstOrDefault(x => x.Id == id);
    return v is null ? Results.NotFound() : Results.Ok(v);
});

app.MapPost("/vehiculos", (Vehiculo v) =>
{
    var nextId = vehiculos.Count == 0 ? 1 : vehiculos.Max(x => x.Id) + 1;
    var created = v with { Id = nextId };
    vehiculos.Add(created);
    return Results.Created($"/vehiculos/{created.Id}", created);
});

app.Run();

public record Vehiculo(int Id, string Placa, string Provincia);
