using Dapper;
using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Repositorios;

public class CatalogoRepositorio : ICatalogoRepositorio
{
    private readonly IConexionBD _conexion;

    public CatalogoRepositorio(IConexionBD conexion)
    {
        _conexion = conexion;
    }

    public List<object> ObtenerPorCadena(int idCadena, bool soloDisponibles = true)
    {
        using var conn = _conexion.ObtenerConexion();
        return conn.Query<object>("SELECT * FROM ... WHERE id_cadena = @Id", new { Id = idCadena }).ToList();
    }

    public object? BuscarItem(int idCadena, string textoBusqueda)
    {
        using var conn = _conexion.ObtenerConexion();
        return conn.QueryFirstOrDefault<object>("SELECT * FROM ... WHERE id_cadena = @Id AND nombre LIKE @Texto", new { Id = idCadena, Texto = $"%{textoBusqueda}%" });
    }

    public bool ExisteCadena(int idCadena)
    {
        using var conn = _conexion.ObtenerConexion();
        return conn.ExecuteScalar<int>("SELECT COUNT(1) FROM CADENAS WHERE id_cadena = @Id", new { Id = idCadena }) > 0;
    }
}
