using McKingYa.Persistencia.Modelos;

namespace McKingYa.Servicios.Interfaces;

public interface IPedidoServicio
{
    decimal VistaPrevia(List<PedidoLinea> lineas);
    int Registrar(Pedido pedido, List<PedidoLinea> lineas);
    List<Pedido> ListarPedidosCliente(int idCliente);
    Pedido? ObtenerPedido(int idPedido);
}
