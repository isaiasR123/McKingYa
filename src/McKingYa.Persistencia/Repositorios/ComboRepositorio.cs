using Dapper;
using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Repositorios;

public class ComboRepositorio : IComboRepositorio
{
    private readonly IConexionBD _conexion;
    public ComboRepositorio(IConexionBD conexion) => _conexion = conexion;
}
