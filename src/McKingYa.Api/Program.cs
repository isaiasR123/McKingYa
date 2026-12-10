using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Repositorios;
using McKingYa.Persistencia.Modelos;  // ✅ ESTA ES LA QUE FALTABA
using McKingYa.Servicios;
using McKingYa.Servicios.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Conexión
builder.Services.AddScoped<IConexionBD, ConexionBD>();

// Repositorios
builder.Services.AddScoped<ICadenaRepositorio, CadenaRepositorio>();
builder.Services.AddScoped<ICatalogoRepositorio, CatalogoRepositorio>();

// ✅ SERVICIOS
builder.Services.AddScoped<ICadenaServicio, CadenaServicio>();
builder.Services.AddScoped<ICatalogoServicio, CatalogoServicio>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/", () => "API McKingYa funcionando ✅");

// ✅ 01 — GET /api/cadenas
app.MapGet("/api/cadenas", (ICadenaServicio servicio) =>
{
    return Results.Ok(servicio.ListarActivas());
})
.WithName("CadenasActivas");

// ✅ 02 — GET /api/cadenas/{id}/catalogo
app.MapGet("/api/cadenas/{idCadena:int}/catalogo", (int idCadena, ICatalogoServicio servicio, string? busqueda, int? idCategoria) =>
{
    try
    {
        var items = servicio.ObtenerPorCadena(idCadena, soloDisponibles: true);

        if (!string.IsNullOrWhiteSpace(busqueda))
            items = items.Where(i => i.GetType().GetProperty("Nombre")?.GetValue(i)?.ToString()?.Contains(busqueda, StringComparison.OrdinalIgnoreCase) == true).ToList();

        if (idCategoria.HasValue)
            items = items.Where(i => i.GetType().GetProperty("IdCategoria")?.GetValue(i)?.Equals(idCategoria.Value) == true).ToList();

        return Results.Ok(items);
    }
    catch (ArgumentException ex)
    {
        return Results.NotFound(new { mensaje = ex.Message });
    }
})
.WithName("CatalogoCadena");

// ✅ 03 — GET /api/admin/cadenas
app.MapGet("/api/admin/cadenas", (ICadenaServicio servicio) =>
{
    return Results.Ok(servicio.ListarTodas());
})
.WithName("TodasLasCadenas");

// ✅ 04 — POST /api/admin/cadenas
app.MapPost("/api/admin/cadenas", (Cadena cadena, ICadenaServicio servicio) =>
{
    try
    {
        var nuevoId = servicio.Crear(cadena);
        return Results.Created($"/api/admin/cadenas/{nuevoId}", new { id = nuevoId, mensaje = "Cadena creada correctamente" });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { mensaje = ex.Message });
    }
})
.Accepts<Cadena>("application/json")
.WithName("CrearCadena");

// ✅ 05 — PATCH /api/admin/cadenas/{id}
app.MapPatch("/api/admin/cadenas/{idCadena:int}", (int idCadena, Cadena datos, ICadenaServicio servicio) =>
{
    try
    {
        var resultado = servicio.Editar(idCadena, datos.Nombre, datos.Activo);
        if (!resultado)
            return Results.NotFound(new { mensaje = "No se encontró la cadena" });

        return Results.Ok(new { mensaje = "Cadena editada correctamente" });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { mensaje = ex.Message });
    }
})
.Accepts<Cadena>("application/json")
.WithName("EditarCadena");


// ✅ 06 — GET /api/admin/cadenas/{id}/catalogo
app.MapGet("/api/admin/cadenas/{idCadena:int}/catalogo", (int idCadena, ICatalogoServicio servicio) =>
{
    try
    {
        var items = servicio.ObtenerPorCadena(idCadena, soloDisponibles: false);
        return Results.Ok(items);
    }
    catch (ArgumentException ex)
    {
        return Results.NotFound(new { mensaje = ex.Message });
    }
})
.WithName("CatalogoAdmin");

app.Run();
