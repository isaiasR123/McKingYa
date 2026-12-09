using Dapper;
using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Servicios.Modelos;

namespace McKingYa.Persistencia.Repositorios;

public class CatalogoRepositorio : ICatalogoRepositorio
{
    private readonly IConexionBD _conexion;

    public CatalogoRepositorio(IConexionBD conexion)
    {
        _conexion = conexion;
    }

    public async Task<bool> ExisteCadenaAsync(int idCadena)
    {
        using var conn = _conexion.ObtenerConexion();
        var existe = await conn.ExecuteScalarAsync<int>(
            "SELECT COUNT(1) FROM CADENAS WHERE id_cadena = @Id",
            new { Id = idCadena });
        return existe > 0;
    }

    public async Task<List<object>> ObtenerPorCadenaAsync(int idCadena, bool soloDisponibles = true)
    {
        using var conn = _conexion.ObtenerConexion();
        var filtro = soloDisponibles ? "AND disponible = 1" : "";

        var productos = await conn.QueryAsync<dynamic>(
            $"SELECT id_producto AS Id, nombre, precio, imagen_url AS ImagenUrl, 'producto' AS Tipo " +
            $"FROM PRODUCTOS p JOIN CATEGORIAS c ON p.id_categoria = c.id_categoria " +
            $"WHERE c.id_cadena = @IdCadena {filtro}");

        var combos = await conn.QueryAsync<dynamic>(
            $"SELECT id_combo AS Id, nombre, precio, imagen_url AS ImagenUrl, 'combo' AS Tipo " +
            $"FROM COMBOS WHERE id_cadena = @IdCadena {filtro}",
            new { IdCadena = idCadena });

        var resultado = productos.ToList<object>();
        resultado.AddRange(combos);
        return resultado;
    }

    public async Task<object?> BuscarItemAsync(int idCadena, string textoBusqueda)
    {
        using var conn = _conexion.ObtenerConexion();
        var busqueda = $"%{textoBusqueda}%";

        // Buscar primero en productos
        var producto = await conn.QueryFirstOrDefaultAsync<dynamic>(
            "SELECT id_producto AS Id, nombre, precio, 'producto' AS Tipo " +
            "FROM PRODUCTOS p JOIN CATEGORIA c ON p.id_categoria = c.id_categoria " +
            "WHERE c.id_cadena = @IdCadena AND p.nombre LIKE @Texto",
            new { IdCadena = idCadena, Texto = busqueda });

        if (producto != null) return producto;

        // Si no está, buscar en combos
        var combo = await conn.QueryFirstOrDefaultAsync<dynamic>(
            "SELECT id_combo AS Id, nombre, precio, 'combo' AS Tipo " +
            "FROM COMBOS WHERE id_cadena = @IdCadena AND nombre LIKE @Texto",
            new { IdCadena = idCadena, Texto = busqueda });

        return combo;
    }
}
