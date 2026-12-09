using Dapper;
using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Repositorios;

public partial class PedidoRepositorio : IPedidoRepositorio
{
    private readonly IConexionBD _conexion;
    public PedidoRepositorio(IConexionBD conexion) => _conexion = conexion;

    public async Task<(int NroPedido, string Mensaje)> RegistrarPedidoAsync(Pedido pedido)
    {
        using var conn = _conexion.ObtenerConexion();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            var sqlPedido = @"INSERT INTO PEDIDOS (id_cadena, id_cliente, fecha_hora, total, estado)
                              VALUES (@IdCadena, @IdCliente, @FechaHora, @Total, @Estado);
                              SELECT LAST_INSERT_ID();";
            var nroPedido = await conn.ExecuteScalarAsync<int>(sqlPedido, pedido, transaction: trans);

            foreach (var linea in pedido.Lineas)
            {
                var sqlLinea = @"INSERT INTO PEDIDO_LINEAS (id_pedido, nombre_item, tipo_item, cantidad, precio_unitario_historico)
                                 VALUES (@IdPedido, @NombreItem, @TipoItem, @Cantidad, @PrecioUnitario);";
                await conn.ExecuteAsync(sqlLinea, new 
                { 
                    IdPedido = nroPedido, 
                    linea.NombreItem, 
                    linea.TipoItem, 
                    linea.Cantidad,
                    PrecioUnitario = linea.PrecioUnitarioHistorico
                }, transaction: trans);
            }
            trans.Commit();
            return (nroPedido, "Pedido registrado correctamente");
        }
        catch (Exception ex)
        {
            trans.Rollback();
            return (0, $"Error: {ex.Message}");
        }
    }

    public async Task<List<Pedido>> ListarPorClienteAsync(int clienteId)
    {
        using var conn = _conexion.ObtenerConexion();
        var pedidos = await conn.QueryAsync<Pedido>(
            "SELECT id_pedido AS IdPedido, id_cadena AS IdCadena, id_cliente AS IdCliente, " +
            "fecha_hora AS FechaHora, total AS Total, estado AS Estado " +
            "FROM PEDIDOS WHERE id_cliente = @ClienteId ORDER BY fecha_hora DESC",
            new { ClienteId = clienteId });
        return pedidos.ToList();
    }
}
