using Dapper;
using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Repositorios;

public class ClienteRepositorio : IClienteRepositorio
{
    private readonly IConexionBD _conexion;
    public ClienteRepositorio(IConexionBD conexion) => _conexion = conexion;

    public async Task<bool> ExisteAsync(int idCliente)
    {
        using var conn = _conexion.ObtenerConexion();
        return await conn.ExecuteScalarAsync<int>(
            "SELECT COUNT(1) FROM CLIENTES WHERE id_cliente = @Id", new { Id = idCliente }) > 0;
    }

    public async Task<Cliente?> ObtenerPorIdAsync(int idCliente)
    {
        using var conn = _conexion.ObtenerConexion();
        return await conn.QueryFirstOrDefaultAsync<Cliente>(
            "SELECT id_cliente AS IdCliente, nombre AS Nombre FROM CLIENTES WHERE id_cliente = @Id", new { Id = idCliente });
    }
}
