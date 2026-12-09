using Dapper;
using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using MySqlConnector;

namespace McKingYa.Persistencia.Repositorios;

public class ClienteRepositorio : IClienteRepositorio
{
    private readonly IConexionBD _conexion;

    public ClienteRepositorio(IConexionBD conexion)
    {
        _conexion = conexion;
    }

    public async Task<bool> ExisteAsync(int idCliente)
    {
        using var conn = _conexion.ObtenerConexion();
        var existe = await conn.ExecuteScalarAsync<int>(
            "SELECT COUNT(1) FROM CLIENTES WHERE id_cliente = @Id",
            new { Id = idCliente });
        return existe > 0;
    }
}
