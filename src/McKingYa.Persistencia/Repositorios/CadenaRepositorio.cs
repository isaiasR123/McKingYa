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
return conn.Query<Cadena>("SELECT id_cadena AS idCadena, nombre, activo FROM CADENAS WHERE activo = 1").ToList();
    }

public List<Cadena> ListarTodas()
    {
using var conn = _conexion.ObtenerConexion();
return conn.Query<Cadena>("SELECT id_cadena AS idCadena, nombre, activo FROM CADENAS").ToList();
    }

public Cadena? ObtenerPorId(int idCadena)
    {
using var conn = _conexion.ObtenerConexion();
return conn.QueryFirstOrDefault<Cadena>("SELECT id_cadena AS idCadena, nombre, activo FROM CADENAS WHERE id_cadena = @id", new { id = idCadena });
    }

public int Crear(Cadena cadena)
    {
using var conn = _conexion.ObtenerConexion();
const string sql = "INSERT INTO CADENAS (nombre, activo) VALUES (@nombre, @activo); SELECT LAST_INSERT_ID();";
return conn.ExecuteScalar<int>(sql, new { nombre = cadena.Nombre, activo = cadena.Activo });
    }

public bool Editar(int idCadena, string nombre, bool activo)
    {
using var conn = _conexion.ObtenerConexion();
const string sql = "UPDATE CADENAS SET nombre = @nombre, activo = @activo WHERE id_cadena = @id";
var filasAfectadas = conn.Execute(sql, new { id = idCadena, nombre, activo });
return filasAfectadas > 0;
    }
}
