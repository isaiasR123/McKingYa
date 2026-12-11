using Dapper;
using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Repositorios;

public class ProductoRepositorio : IProductoRepositorio
{
    private readonly IConexionBD _conexion;
    public ProductoRepositorio(IConexionBD conexion) => _conexion = conexion;

    public int Crear(Producto producto)
    {
        using var conn = _conexion.ObtenerConexion();
        const string sql = "INSERT INTO productos (id_cadena, id_categoria, nombre, precio, disponible) VALUES (@id_cadena, @id_categoria, @nombre, @precio, @disponible); SELECT LAST_INSERT_ID();";
        return conn.ExecuteScalar<int>(sql, new { id_cadena = producto.IdCadena, id_categoria = producto.IdCategoria, nombre = producto.Nombre, precio = producto.Precio, disponible = producto.Disponible });
    }

    public bool Editar(int idProducto, string nombre, decimal precio, bool disponible)
{
    using var conn = _conexion.ObtenerConexion();
    const string sql = "UPDATE productos SET nombre = @nombre, precio = @precio, disponible = @disponible WHERE id = @id";
    var filasAfectadas = conn.Execute(sql, new { id = idProducto, nombre, precio, disponible });
    return filasAfectadas > 0;
}

}
