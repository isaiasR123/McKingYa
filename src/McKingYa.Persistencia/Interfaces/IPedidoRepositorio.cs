using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Interfaces;

public interface IPedidoRepositorio
{
    Task<(int NroPedido, string Mensaje)> RegistrarPedidoAsync(Pedido pedido);
    Task<List<Pedido>> ListarPorClienteAsync(int clienteId);
}
