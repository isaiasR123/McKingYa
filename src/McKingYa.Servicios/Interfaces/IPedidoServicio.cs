using McKingYa.Api.Dtos;

namespace McKingYa.Servicios.Interfaces;

public interface IPedidoServicio
{
    PedidoVistaPreviaDto VistaPrevia(PedidoCrearDto dto);
    int Registrar(PedidoCrearDto dto);
    List<PedidoHistorialDto> ListarPedidosCliente(int idCliente);
    PedidoDetalleDto? ObtenerPedido(int idPedido);
}
