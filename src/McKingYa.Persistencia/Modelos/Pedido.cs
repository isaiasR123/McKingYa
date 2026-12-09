namespace McKingYa.Persistencia.Modelos;


public class Pedido
{
    public int IdPedido { get; set; }
    public int IdCadena { get; set; }
    public int IdCliente { get; set; }
    public DateTime FechaHora { get; set; }
    public decimal Total { get; set; }
    public string Estado { get; set; } = string.Empty;
    public List<PedidoLinea> Lineas { get; set; } = new();
}

public class PedidoLinea
{
    public int IdLinea { get; set; }
    public string NombreItem { get; set; } = string.Empty;
    public string TipoItem { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioUnitarioHistorico { get; set; }
}
