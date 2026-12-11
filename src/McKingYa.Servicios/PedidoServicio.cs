using McKingYa.Api.Dtos;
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

public PedidoVistaPreviaDto VistaPrevia(PedidoCrearDto dto)
    {
        if(dto.Lineas == null || dto.Lineas.Count == 0)
            throw new ArgumentException("El pedido no tiene productos");

        var lineasEntidad = dto.Lineas.Select(l => new PedidoLinea
        {
            NombreItem = l.NombreItem,
            TipoItem = l.TipoItem,
            Cantidad = l.Cantidad,
            PrecioUnitarioHistorico = l.PrecioUnitarioHistorico
        }).ToList();

        var total = _pedidoRepositorio.CalcularTotal(lineasEntidad);

        return new PedidoVistaPreviaDto
        {
            Lineas = dto.Lineas,
            Total = total
        };
    }

public int Registrar(PedidoCrearDto dto)
    {
        if(dto.Lineas == null || dto.Lineas.Count == 0)
            throw new ArgumentException("El pedido no tiene productos");

        var pedidoEntidad = new Pedido
        {
            IdCadena = dto.IdCadena,
            IdCliente = dto.IdCliente,
            FechaHora = DateTime.Now,
            Estado = "Pendiente"
        };

        var lineasEntidad = dto.Lineas.Select(l => new PedidoLinea
        {
            NombreItem = l.NombreItem,
            TipoItem = l.TipoItem,
            Cantidad = l.Cantidad,
            PrecioUnitarioHistorico = l.PrecioUnitarioHistorico
        }).ToList();

        return _pedidoRepositorio.RegistrarPedido(pedidoEntidad, lineasEntidad);
    }

public List<PedidoHistorialDto> ListarPedidosCliente(int idCliente)
{
    var entidades = _pedidoRepositorio.ListarPorCliente(idCliente);
    return entidades.Select(e => new PedidoHistorialDto
    {
        IdPedido = e.IdPedido,
        FechaHora = e.FechaHora,
        Total = e.Total,
        Estado = e.Estado
    }).ToList();
}

public PedidoDetalleDto? ObtenerPedido(int idPedido)
{
    var entidad = _pedidoRepositorio.ObtenerPorId(idPedido);
    if (entidad == null) return null;
    
    return new PedidoDetalleDto
    {
        IdPedido = entidad.IdPedido,
        IdCadena = entidad.IdCadena,
        IdCliente = entidad.IdCliente,
        FechaHora = entidad.FechaHora,
        Total = entidad.Total,
        Estado = entidad.Estado
    };
}
}
