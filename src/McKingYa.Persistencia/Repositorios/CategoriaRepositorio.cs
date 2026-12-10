using Dapper;
using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Repositorios;

public class CategoriaRepositorio : ICategoriaRepositorio
{
    private readonly IConexionBD _conexion;
    public CategoriaRepositorio(IConexionBD conexion) => _conexion = conexion;
}
