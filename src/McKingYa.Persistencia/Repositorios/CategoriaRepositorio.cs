using Dapper;
using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Repositorios;

public class CategoriaRepositorio : ICategoriaRepositorio
{
    private readonly IConexionBD _conexion;
    public CategoriaRepositorio(IConexionBD conexion) => _conexion = conexion;

    public async Task<int> CrearAsync(Categoria categoria)
    {
        using var conn = _conexion.ObtenerConexion();
        var sql = "INSERT INTO CATEGORIAS (id_cadena, nombre) VALUES (@IdCadena, @Nombre); SELECT LAST_INSERT_ID();";
        return await conn.ExecuteScalarAsync<int>(sql, categoria);
    }
}
