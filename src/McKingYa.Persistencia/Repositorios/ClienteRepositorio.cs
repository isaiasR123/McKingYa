using Dapper;
using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Repositorios;

public class ClienteRepositorio : IClienteRepositorio
{
    private readonly IConexionBD _conexion;
    public ClienteRepositorio(IConexionBD conexion) => _conexion = conexion;

    public bool Existe(int idCliente)
    {
        using var conn = _conexion.ObtenerConexion();
        return conn.ExecuteScalar<int>("SELECT COUNT(1) FROM CLIENTES WHERE id_cliente = @Id", new { Id = idCliente }) > 0;
    }

    public Cliente? ObtenerPorId(int idCliente)
    {
        using var conn = _conexion.ObtenerConexion();
        return conn.QueryFirstOrDefault<Cliente>("SELECT * FROM CLIENTES WHERE id_cliente = @Id", new { Id = idCliente });
    }
}
