var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(opciones => opciones.SwaggerEndpoint("/openapi/v1.json", "Liga API"));
}

const int MinFecha = 1;
const int MinGoles = 0;
const string MensajePartidoInvalido = "Partido inválido";
const string MensajeEquipoInexistente = "Equipo inexistente";

Equipo[] equipos =
[
    new Equipo("camba-cua", "Camba Cuá FC"),
    new Equipo("mandiyu", "Deportivo Mandiyú"),
    new Equipo("boca-unidos", "Boca Unidos"),
    new Equipo("alvear", "Alvear"),
    new Equipo("curupay", "Curupay"),
    new Equipo("sportivo", "Sportivo"),
    new Equipo("river", "River Plate"),
    new Equipo("boca", "Boca Juniors"),
];

// Partidos en memoria: se reinician al reiniciar la API.
List<Partido> partidos =
[
    new(1, 1, "camba-cua", "river", 2, 1),
    new(2, 1, "mandiyu", "boca", 1, 1),
    new(3, 1, "boca-unidos", "alvear", 3, 0),
    new(4, 1, "curupay", "sportivo", 0, 2),
    new(5, 2, "river", "mandiyu", 0, 1),
    new(6, 2, "boca", "camba-cua", 2, 2),
    new(7, 2, "alvear", "curupay", 1, 0),
    new(8, 2, "sportivo", "boca-unidos", 1, 1),
    new(9, 3, "camba-cua", "mandiyu", null, null),
    new(10, 3, "boca-unidos", "river", null, null),
    new(11, 3, "boca", "alvear", null, null),
    new(12, 3, "sportivo", "curupay", null, null),
];

app.MapGet("/equipos", () => equipos);

app.MapPost("/partidos", (NuevoPartido nuevo) =>
{
    if (!EsPartidoValido(nuevo, equipos))
        return Results.Problem(MensajePartidoInvalido, statusCode: StatusCodes.Status400BadRequest);

    var partido = new Partido(partidos.Max(p => p.Id) + 1, nuevo.Fecha!.Value, nuevo.Local!, nuevo.Visitante!,
        nuevo.GolesLocal, nuevo.GolesVisitante);
    partidos.Add(partido);
    return Results.Created($"/equipos/{partido.Local}/partidos", partido);
})
.WithName("CargarPartido")
.Produces<Partido>(StatusCodes.Status201Created)
.ProducesProblem(StatusCodes.Status400BadRequest);

app.MapGet("/equipos/{id}/partidos", (string id) =>
{
    if (!equipos.Any(e => e.Id == id))
        return Results.Problem(MensajeEquipoInexistente, statusCode: StatusCodes.Status404NotFound);

    return Results.Ok(partidos.Where(p => p.Local == id || p.Visitante == id).OrderBy(p => p.Fecha));
})
.WithName("ObtenerPartidosDeEquipo")
.Produces<IEnumerable<Partido>>()
.ProducesProblem(StatusCodes.Status404NotFound);

app.Run();

static bool EsPartidoValido(NuevoPartido nuevo, Equipo[] equipos)
{
    var hayDatos = nuevo.Fecha >= MinFecha && nuevo.GolesLocal >= MinGoles && nuevo.GolesVisitante >= MinGoles;
    var existenEquipos = equipos.Any(e => e.Id == nuevo.Local) && equipos.Any(e => e.Id == nuevo.Visitante);
    return hayDatos && existenEquipos && nuevo.Local != nuevo.Visitante;
}

public record Equipo(string Id, string Nombre);

public record NuevoPartido(int? Fecha, string? Local, string? Visitante, int? GolesLocal, int? GolesVisitante);

public record Partido(int Id, int Fecha, string Local, string Visitante, int? GolesLocal, int? GolesVisitante);

public partial class Program;
