using McKingYa.Api.Dtos;
using McKingYa.Servicios.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace McKingYa.Api.Endpoints;

public static class PedidosEndpoints
{
    public static void Map(WebApplication app)
    {
        var grupo = app.MapGroup("/api/pedidos")
            .WithTags("Pedidos");

        // 11 POST /api/pedidos/vista-previa
        grupo.MapPost("/vista-previa", ([FromBody] PedidoCrearDto dto, IPedidoServicio servicio) =>
        {
            var vista = servicio.CalcularVistaPrevia(dto);
            return Results.Ok(vista);
        })
        .WithName("VistaPreviaPedido");

        // 12 POST /api/pedidos
        grupo.MapPost("", ([FromBody] PedidoCrearDto dto, IPedidoServicio servicio) =>
        {
            var nuevoId = servicio.RegistrarPedido(dto);
            return Results.Created($"/api/pedidos/{nuevoId}", nuevoId);
        })
        .WithName("RegistrarPedido");

        // 13 GET /api/pedidos
        grupo.MapGet("", (int idCliente, IPedidoServicio servicio) =>
        {
            var historial = servicio.ListarPorCliente(idCliente);
            return Results.Ok(historial);
        })
        .WithName("HistorialPedidos");

        // 14 GET /api/pedidos/{idPedido}
        grupo.MapGet("/{idPedido:int}", (int idPedido, IPedidoServicio servicio) =>
        {
            var detalle = servicio.ObtenerDetalle(idPedido);
            return detalle != null ? Results.Ok(detalle) : Results.NotFound("Pedido no encontrado");
        })
        .WithName("DetallePedido");
    }
}
