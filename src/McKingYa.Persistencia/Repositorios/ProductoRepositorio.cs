using Dapper;
using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Repositorios;

public class ProductoRepositorio : IProductoRepositorio
{
    private readonly IConexionBD _conexion;
    public ProductoRepositorio(IConexionBD conexion) => _conexion = conexion;
}
