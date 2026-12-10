using McKingYa.Persistencia.Modelos;

namespace McKingYa.Servicios.Interfaces;

public interface ICadenaServicio
{
    List<Cadena> ListarActivas();
    List<Cadena> ListarTodas();
    Cadena? ObtenerPorId(int idCadena);
    int Crear(Cadena cadena);
    bool Editar(int idCadena, string nombre, bool activo);
}
