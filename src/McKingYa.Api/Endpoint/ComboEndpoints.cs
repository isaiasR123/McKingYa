using McKingYa.Api.Dtos;
using McKingYa.Servicios.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace McKingYa.Api.Endpoints;

public static class CombosEndpoints
{
    public static void Map(WebApplication app)
    {
        var grupo = app.MapGroup("/api/admin")
            .WithTags("Combos");

        // 09 POST /api/admin/cadenas/{idCadena}/items
        grupo.MapPost("/cadenas/{idCadena:int}/items", (int idCadena, [FromBody] ComboCrearDto dto, IComboServicio servicio) =>
        {
            var nuevoId = servicio.Crear(idCadena, dto);
            return Results.Created($"/api/admin/items/{nuevoId}", nuevoId);
        })
        .WithName("CrearCombo");

        // 10 PATCH /api/admin/items/{idCombo}
        grupo.MapPatch("/items/{idCombo:int}", (int idCombo, [FromBody] ComboEditarDto dto, IComboServicio servicio) =>
        {
            var ok = servicio.Editar(idCombo, dto);
            return ok ? Results.Ok("Combo actualizado") : Results.NotFound("Combo no encontrado");
        })
        .WithName("EditarCombo");
    }
}
