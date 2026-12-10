using McKingYa.Persistencia.Modelos;

namespace McKingYa.Servicios.Interfaces;

public interface ICatalogoServicio
{
    List<object> ObtenerPorCadena(int idCadena, bool soloDisponibles = true);
    object? BuscarItem(int idCadena, string textoBusqueda);
    bool ExisteCadena(int idCadena);
}
