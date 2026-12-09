using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace McKingYa.Persistencia.Conexion;

public interface IConexionBD
{
    MySqlConnection ObtenerConexion();
}

public class ConexionBD : IConexionBD
{
    private readonly IConfiguration _config;

    public ConexionBD(IConfiguration config)
    {
        _config = config;
        return;
    }

    public MySqlConnection ObtenerConexion()
    {
        return new MySqlConnection(_config.GetConnectionString("Default"));
    }
}
