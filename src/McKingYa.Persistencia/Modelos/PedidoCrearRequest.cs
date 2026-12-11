namespace McKingYa.Persistencia.Modelos;

public class PedidoCrearRequest
{
    public Pedido Pedido { get; set; } = new();
    public List<PedidoLinea> Lineas { get; set; } = new();
}
