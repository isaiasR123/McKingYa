using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Interfaces;

public interface ICatalogoRepositorio
{
    Task<List<object>> ObtenerPorCadenaAsync(int idCadena, bool soloDisponibles = true);
    Task<object?> BuscarItemAsync(int idCadena, string textoBusqueda);
    Task<bool> ExisteCadenaAsync(int idCadena);
}
