using Dapper;
using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Repositorios;

public class CadenaRepositorio : ICadenaRepositorio
{
    private readonly IConexionBD _conexion;

    public CadenaRepositorio(IConexionBD conexion)
    {
        _conexion = conexion;
    }

    public async Task<List<Cadena>> ListarActivasAsync()
    {
        using var conn = _conexion.ObtenerConexion();
        var cadenas = await conn.QueryAsync<Cadena>(
            "SELECT id_cadena AS IdCadena, nombre AS Nombre, activo AS Activo " +
            "FROM CADENAS WHERE activo = 1 ORDER BY nombre");
        return cadenas.ToList();
    }

    public async Task<List<Cadena>> ListarTodasAsync()
    {
        using var conn = _conexion.ObtenerConexion();
        var cadenas = await conn.QueryAsync<Cadena>(
            "SELECT id_cadena AS IdCadena, nombre AS Nombre, activo AS Activo " +
            "FROM CADENAS ORDER BY nombre");
        return cadenas.ToList();
    }

    public async Task<Cadena?> ObtenerPorIdAsync(int idCadena)
    {
        using var conn = _conexion.ObtenerConexion();
        return await conn.QueryFirstOrDefaultAsync<Cadena>(
            "SELECT id_cadena AS IdCadena, nombre AS Nombre, activo AS Activo " +
            "FROM CADENAS WHERE id_cadena = @Id",
            new { Id = idCadena });
    }

    public async Task<int> CrearAsync(Cadena cadena)
    {
        using var conn = _conexion.ObtenerConexion();
        var sql = "INSERT INTO CADENAS (nombre, activo) VALUES (@Nombre, @Activo); " +
                  "SELECT LAST_INSERT_ID();";
        return await conn.ExecuteScalarAsync<int>(sql, cadena);
    }

    public async Task<bool> EditarAsync(int idCadena, string nuevoNombre, bool nuevaActivo)
    {
        using var conn = _conexion.ObtenerConexion();
        var filas = await conn.ExecuteAsync(
            "UPDATE CADENAS SET nombre = @Nombre, activo = @Activo WHERE id_cadena = @Id",
            new { Nombre = nuevoNombre, Activo = nuevaActivo, Id = idCadena });
        return filas > 0;
    }
}
