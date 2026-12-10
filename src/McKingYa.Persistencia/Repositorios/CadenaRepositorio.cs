using Dapper;
using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Repositorios;

public class CadenaRepositorio : ICadenaRepositorio
{
    private readonly IConexionBD _conexion;
    public CadenaRepositorio(IConexionBD conexion) => _conexion = conexion;

    public List<Cadena> ListarActivas()
    {
        using var conn = _conexion.ObtenerConexion();
        return conn.Query<Cadena>("SELECT * FROM cadenas WHERE activo = 1").ToList();
    }

    public List<Cadena> ListarTodas()
    {
        using var conn = _conexion.ObtenerConexion();
        return conn.Query<Cadena>("SELECT * FROM cadenas").ToList();
    }

    public Cadena? ObtenerPorId(int idCadena)
    {
        using var conn = _conexion.ObtenerConexion();
        return conn.QueryFirstOrDefault<Cadena>("SELECT * FROM cadenas WHERE id = @id", new { id = idCadena });
    }

    public int Crear(Cadena cadena)
    {
        using var conn = _conexion.ObtenerConexion();
        const string sql = "INSERT INTO cadenas (nombre, activo) VALUES (@nombre, @activo); SELECT LAST_INSERT_ID();";
        return conn.ExecuteScalar<int>(sql, new { nombre = cadena.Nombre, activo = cadena.Activo });
    }

    public bool Editar(int idCadena, string nombre, bool activo)
    {
       using var conn = _conexion.ObtenerConexion();
    const string sql = "UPDATE cadenas SET nombre = @nombre, activo = @activo WHERE id = @id";
    var filasAfectadas = conn.Execute(sql, new { id = idCadena, nombre, activo });
    return filasAfectadas > 0;
    }
    
}
