using Dapper;
using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Repositorios;

public class ProductoRepositorio : IProductoRepositorio
{
    private readonly IConexionBD _conexion;
    public ProductoRepositorio(IConexionBD conexion) => _conexion = conexion;

    public async Task<int> CrearAsync(Producto producto)
    {
        using var conn = _conexion.ObtenerConexion();
        var sql = @"INSERT INTO PRODUCTOS (id_categoria, nombre, precio, imagen_url, disponible) 
                    VALUES (@IdCategoria, @Nombre, @Precio, @ImagenUrl, @Disponible); 
                    SELECT LAST_INSERT_ID();";
        return await conn.ExecuteScalarAsync<int>(sql, producto);
    }

    public async Task<bool> EditarAsync(int id, Producto producto)
    {
        using var conn = _conexion.ObtenerConexion();
        var sql = @"UPDATE PRODUCTOS SET nombre=@Nombre, precio=@Precio, imagen_url=@ImagenUrl, disponible=@Disponible 
                    WHERE id_producto=@Id";
        var filas = await conn.ExecuteAsync(sql, new { producto.Nombre, producto.Precio, producto.ImagenUrl, producto.Disponible, Id = id });
        return filas > 0;
    }
}
