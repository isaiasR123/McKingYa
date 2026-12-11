using McKingYa.Api.Dtos;
using McKingYa.Servicios.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace McKingYa.Api.Endpoints;

public static class CadenasEndpoints
{
    public static void Map(WebApplication app)
    {
        var grupo = app.MapGroup("/api")
            .WithTags("Cadenas");

        // 01 GET /api/cadenas
        grupo.MapGet("/cadenas", (ICadenaServicio servicio) =>
        {
            return Results.Ok(servicio.ListarActivas());
        })
        .WithName("ListarCadenasActivas");

        // 03 GET /api/admin/cadenas
        grupo.MapGet("/admin/cadenas", (ICadenaServicio servicio) =>
        {
            return Results.Ok(servicio.ListarTodas());
        })
        .WithName("ListarTodasCadenas");

        // 04 POST /api/admin/cadenas
        grupo.MapPost("/admin/cadenas", ([FromBody] CadenaCrearDto dto, ICadenaServicio servicio) =>
        {
            var nuevoId = servicio.Crear(dto);
            return Results.Created($"/api/cadenas/{nuevoId}", nuevoId);
        })
        .WithName("CrearCadena");

        // 05 PATCH /api/admin/cadenas/{idCadena}
        grupo.MapPatch("/admin/cadenas/{idCadena:int}", (int idCadena, [FromBody] CadenaEditarDto dto, ICadenaServicio servicio) =>
        {
            var ok = servicio.Editar(idCadena, dto);
            return ok ? Results.Ok("Cadena actualizada correctamente") : Results.NotFound("Cadena no encontrada");
        })
        .WithName("EditarCadena");
    }
}
