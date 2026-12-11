using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Modelos;
using McKingYa.Servicios.Interfaces;

namespace McKingYa.Servicios;

public class PedidoServicio : IPedidoServicio
{
    private readonly IPedidoRepositorio _pedidoRepositorio;

    public PedidoServicio(IPedidoRepositorio pedidoRepositorio)
    {
        _pedidoRepositorio = pedidoRepositorio;
    }

    public decimal VistaPrevia(List<PedidoLinea> lineas)
    {
        if(lineas == null || lineas.Count == 0)
            throw new ArgumentException("El pedido no tiene productos");

        return _pedidoRepositorio.CalcularTotal(lineas);
    }

    public int Registrar(Pedido pedido, List<PedidoLinea> lineas)
    {
        if(lineas == null || lineas.Count == 0)
            throw new ArgumentException("El pedido no tiene productos");

        return _pedidoRepositorio.RegistrarPedido(pedido, lineas);
    }
    public List<Pedido> ListarPedidosCliente(int idCliente)
{
    return _pedidoRepositorio.ListarPorCliente(idCliente);
}

public Pedido? ObtenerPedido(int idPedido)
{
    return _pedidoRepositorio.ObtenerPorId(idPedido);
}


}
