using Dapper;
using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Repositorios;

public class PedidoRepositorio : IPedidoRepositorio
{
    private readonly IConexionBD _conexion;
    public PedidoRepositorio(IConexionBD conexion) => _conexion = conexion;

    public decimal CalcularTotal(List<PedidoLinea> lineas)
    {
        decimal total = 0;
        foreach(var linea in lineas)
        {
            total += linea.PrecioUnitarioHistorico * linea.Cantidad;
        }
        return total;
    }

    public int RegistrarPedido(Pedido pedido, List<PedidoLinea> lineas)
    {
        using var conn = _conexion.ObtenerConexion();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            const string sqlPedido = "INSERT INTO pedidos (id_cadena, id_cliente, fecha_hora, total, estado) VALUES (@idCadena, @idCliente, @fechaHora, @total, @estado); SELECT LAST_INSERT_ID();";
            var idPedido = conn.ExecuteScalar<int>(sqlPedido, new { idCadena = pedido.IdCadena, idCliente = pedido.IdCliente, fechaHora = pedido.FechaHora, total = pedido.Total, estado = pedido.Estado }, trans);

            foreach(var linea in lineas)
            {
                const string sqlLinea = "INSERT INTO pedido_lineas (id_pedido, nombre_item, tipo_item, cantidad, precio_unitario_historico) VALUES (@idPedido, @nombreItem, @tipoItem, @cantidad, @precioUnitarioHistorico)";
                conn.Execute(sqlLinea, new { idPedido, nombreItem = linea.NombreItem, tipoItem = linea.TipoItem, cantidad = linea.Cantidad, precioUnitarioHistorico = linea.PrecioUnitarioHistorico }, trans);
            }
            trans.Commit();
            return idPedido;
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }

    public List<Pedido> ListarPorCliente(int idCliente)
{
    using var conn = _conexion.ObtenerConexion();
    return conn.Query<Pedido>("SELECT * FROM pedidos WHERE id_cliente = @idCliente", new { idCliente }).ToList();
}
public Pedido? ObtenerPorId(int idPedido)
{
    using var conn = _conexion.ObtenerConexion();
    return conn.QueryFirstOrDefault<Pedido>("SELECT * FROM pedidos WHERE id_pedido = @id", new { id = idPedido });
}


}
