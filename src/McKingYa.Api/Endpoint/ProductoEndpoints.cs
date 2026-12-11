using McKingYa.Api.Dtos;
using McKingYa.Servicios.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace McKingYa.Api.Endpoints;

public static class ProductosEndpoints
{
    public static void Map(WebApplication app)
    {
        var grupo = app.MapGroup("/api/admin")
            .WithTags("Productos");

        // 09 POST /api/admin/cadenas/{idCadena}/items
        grupo.MapPost("/cadenas/{idCadena:int}/items", (int idCadena, [FromBody] ProductoCrearDto dto, IProductoServicio servicio) =>
        {
            var nuevoId = servicio.Crear(idCadena, dto);
            return Results.Created($"/api/admin/items/{nuevoId}", nuevoId);
        })
        .WithName("CrearProducto");

        // 10 PATCH /api/admin/items/{idProducto}
        grupo.MapPatch("/items/{idProducto:int}", (int idProducto, [FromBody] ProductoEditarDto dto, IProductoServicio servicio) =>
        {
            var ok = servicio.Editar(idProducto, dto);
            return ok ? Results.Ok("Producto actualizado") : Results.NotFound("Producto no encontrado");
        })
        .WithName("EditarProducto");
    }
}
