using Dapper;
using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Repositorios;

public class PedidoRepositorio : IPedidoRepositorio
{
    private readonly IConexionBD _conexion;

    public PedidoRepositorio(IConexionBD conexion)
    {
        _conexion = conexion;
    }

    public async Task<(int NroPedido, string Mensaje)> RegistrarPedidoAsync(Pedido pedido)
    {
        using var conn = _conexion.ObtenerConexion();
        conn.Open();
        using var trans = conn.BeginTransaction();
        try
        {
            // Insertar el pedido
            var sqlPedido = @"INSERT INTO PEDIDOS (id_cadena, id_cliente, fecha_hora, total, estado)
                              VALUES (@IdCadena, @IdCliente, @FechaHora, @Total, @Estado);
                              SELECT LAST_INSERT_ID();";
            
            var nroPedido = await conn.ExecuteScalarAsync<int>(sqlPedido, pedido, transaction: trans);

            // Insertar cada línea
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
}
