var builder = WebApplication.CreateBuilder(args);

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Colección en memoria
var alumnos = new List<string> { "Ana", "Luis", "Carla" };

// Nivel 2: Recursos + Verbos HTTP + Códigos de estado correctos

// GET - obtener todos
app.MapGet("/alumnos", () =>
    Results.Ok(alumnos))
.WithSummary("Obtiene la lista de todos los alumnos")
.WithDescription("Devuelve todos los alumnos registrados en la colección");

// GET - obtener uno
app.MapGet("/alumnos/{id}", (int id) =>
    id >= 0 && id < alumnos.Count
        ? Results.Ok(alumnos[id])
        : Results.NotFound("Alumno no encontrado"))
.WithSummary("Obtiene un alumno por ID")
.WithDescription("Devuelve el nombre del alumno correspondiente al índice proporcionado");

// POST - crear
app.MapPost("/alumnos", (string alumno) =>
{
    if (string.IsNullOrWhiteSpace(alumno))
        return Results.BadRequest("El nombre no puede estar vacío");

    alumnos.Add(alumno);
    var id = alumnos.Count - 1;
    return Results.Created($"/alumnos/{id}", alumno);
})
.WithSummary("Crea un nuevo alumno")
.WithDescription("Agrega un nuevo alumno a la colección y devuelve la ubicación del recurso creado");

// PUT - actualizar
app.MapPut("/alumnos/{id}", (int id, string nuevo) =>
{
    if (string.IsNullOrWhiteSpace(nuevo))
        return Results.BadRequest("El nombre no puede estar vacío");

    if (id >= 0 && id < alumnos.Count)
    {
        alumnos[id] = nuevo;
        return Results.NoContent();
    }
    return Results.NotFound("Alumno no encontrado");
})
.WithSummary("Actualiza un alumno existente")
.WithDescription("Modifica el nombre de un alumno existente en la colección");

// DELETE - eliminar
app.MapDelete("/alumnos/{id}", (int id) =>
{
    if (id >= 0 && id < alumnos.Count)
    {
        alumnos.RemoveAt(id);
        return Results.NoContent();
    }
    return Results.NotFound("Alumno no encontrado");
})
.WithSummary("Elimina un alumno")
.WithDescription("Quita un alumno de la colección si existe");

app.Run();
