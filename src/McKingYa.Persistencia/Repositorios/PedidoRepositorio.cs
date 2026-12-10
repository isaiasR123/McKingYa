using Dapper;
using McKingYa.Persistencia.Conexion;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Repositorios;

public partial class PedidoRepositorio : IPedidoRepositorio
{
    private readonly IConexionBD _conexion;
    public PedidoRepositorio(IConexionBD conexion) => _conexion = conexion;
}
