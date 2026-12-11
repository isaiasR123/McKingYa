using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Interfaces;

public interface IPedidoRepositorio
{
    decimal CalcularTotal(List<PedidoLinea> lineas);
    int RegistrarPedido(Pedido pedido, List<PedidoLinea> lineas);
    List<Pedido> ListarPorCliente(int idCliente);
    Pedido? ObtenerPorId(int idPedido);
}
