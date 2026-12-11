namespace McKingYa.Api.Dtos;

public class PedidoLineaDto
{
    public string NombreItem { get; set; } = string.Empty;
    public string TipoItem { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioUnitarioHistorico { get; set; }
}

public class PedidoVistaPreviaDto
{
    public List<PedidoLineaDto> Lineas { get; set; } = new();
    public decimal Total { get; set; }
}

public class PedidoCrearDto
{
    public int IdCadena { get; set; }
    public int IdCliente { get; set; }
    public List<PedidoLineaDto> Lineas { get; set; } = new();
}

public class PedidoHistorialDto
{
    public int IdPedido { get; set; }
    public DateTime FechaHora { get; set; }
    public decimal Total { get; set; }
    public string Estado { get; set; } = string.Empty;
}

public class PedidoDetalleDto
{
    public int IdPedido { get; set; }
    public int IdCadena { get; set; }
    public int IdCliente { get; set; }
    public DateTime FechaHora { get; set; }
    public decimal Total { get; set; }
    public string Estado { get; set; } = string.Empty;
    public List<PedidoLineaDto> Lineas { get; set; } = new();
}
