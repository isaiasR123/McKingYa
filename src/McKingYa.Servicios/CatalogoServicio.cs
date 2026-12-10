using McKingYa.Persistencia.Interfaces;
using McKingYa.Servicios.Interfaces;

namespace McKingYa.Servicios;

public class CatalogoServicio : ICatalogoServicio
{
    private readonly ICatalogoRepositorio _catalogoRepositorio;

    public CatalogoServicio(ICatalogoRepositorio catalogoRepositorio)
    {
        _catalogoRepositorio = catalogoRepositorio;
    }

    public List<object> ObtenerPorCadena(int idCadena, bool soloDisponibles = true)
    {
        if (!_catalogoRepositorio.ExisteCadena(idCadena))
            throw new ArgumentException("La cadena indicada no existe");

        return _catalogoRepositorio.ObtenerPorCadena(idCadena, soloDisponibles);
    }

    public object? BuscarItem(int idCadena, string textoBusqueda)
    {
        if (!_catalogoRepositorio.ExisteCadena(idCadena))
            throw new ArgumentException("La cadena indicada no existe");

        return _catalogoRepositorio.BuscarItem(idCadena, textoBusqueda);
    }

    public bool ExisteCadena(int idCadena)
    {
        return _catalogoRepositorio.ExisteCadena(idCadena);
    }
}
