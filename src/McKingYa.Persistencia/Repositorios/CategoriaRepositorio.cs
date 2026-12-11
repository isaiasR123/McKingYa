using Dapper;
using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Repositorios;

public class CategoriaRepositorio : ICategoriaRepositorio
{
    private readonly IConexionBD _conexion;
    public CategoriaRepositorio(IConexionBD conexion) => _conexion = conexion;

    public int Crear(Categoria categoria)
    {
        using var conn = _conexion.ObtenerConexion();
        const string sql = "INSERT INTO categorias (id_cadena, nombre) VALUES (@id_cadena, @nombre); SELECT LAST_INSERT_ID();";
        return conn.ExecuteScalar<int>(sql, new { id_cadena = categoria.IdCadena, nombre = categoria.Nombre });
    }

    public bool Editar(int idCategoria, string nombre)
{
    using var conn = _conexion.ObtenerConexion();
    const string sql = "UPDATE categorias SET nombre = @nombre WHERE id = @id";
    var filasAfectadas = conn.Execute(sql, new { id = idCategoria, nombre });
    return filasAfectadas > 0;
}

}
