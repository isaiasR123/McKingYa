using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Interfaces;

public interface ICatalogoRepositorio
{
    List<object> ObtenerPorCadena(int idCadena, bool soloDisponibles = true);
    object? BuscarItem(int idCadena, string textoBusqueda);
    bool ExisteCadena(int idCadena);
}
