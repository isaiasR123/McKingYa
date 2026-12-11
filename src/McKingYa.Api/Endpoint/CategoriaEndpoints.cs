using McKingYa.Api.Dtos;
using McKingYa.Servicios.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace McKingYa.Api.Endpoints;

public static class CategoriasEndpoints
{
    public static void Map(WebApplication app)
    {
        var grupo = app.MapGroup("/api/admin")
            .WithTags("Categorias");

        // 07 POST /api/admin/cadenas/{idCadena}/categorias
        grupo.MapPost("/cadenas/{idCadena:int}/categorias", (int idCadena, [FromBody] CategoriaCrearDto dto, ICategoriaServicio servicio) =>
        {
            var nuevoId = servicio.Crear(idCadena, dto);
            return Results.Created($"/api/admin/categorias/{nuevoId}", nuevoId);
        })
        .WithName("CrearCategoria");

        // 08 PATCH /api/admin/categorias/{idCategoria}
        grupo.MapPatch("/categorias/{idCategoria:int}", (int idCategoria, [FromBody] CategoriaEditarDto dto, ICategoriaServicio servicio) =>
        {
            var ok = servicio.Editar(idCategoria, dto);
            return ok ? Results.Ok("Categoría actualizada") : Results.NotFound("Categoría no encontrada");
        })
        .WithName("EditarCategoria");
    }
}
