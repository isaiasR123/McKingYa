using McKingYa.Api.Dtos;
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

public List<CatalogoItemDto> ObtenerPorCadena(int idCadena, bool soloDisponibles = true)
    {
        if (!_catalogoRepositorio.ExisteCadena(idCadena))
            throw new ArgumentException("La cadena indicada no existe");

        var entidades = _catalogoRepositorio.ObtenerPorCadena(idCadena, soloDisponibles);
        
        return entidades.Select(e => new CatalogoItemDto
        {
            IdItem = (int)e.GetType().GetProperty("IdItem")!.GetValue(e)!,
            Nombre = (string)e.GetType().GetProperty("Nombre")!.GetValue(e)!,
            Precio = (decimal)e.GetType().GetProperty("Precio")!.GetValue(e)!,
            Disponible = (bool)e.GetType().GetProperty("Disponible")!.GetValue(e)!,
            Tipo = (string)e.GetType().GetProperty("Tipo")!.GetValue(e)!
        }).ToList();
    }

public CatalogoItemDto? BuscarItem(int idCadena, string textoBusqueda)
    {
        if (!_catalogoRepositorio.ExisteCadena(idCadena))
            throw new ArgumentException("La cadena indicada no existe");

        var entidad = _catalogoRepositorio.BuscarItem(idCadena, textoBusqueda);
        if (entidad == null) return null;

        return new CatalogoItemDto
        {
            IdItem = (int)entidad.GetType().GetProperty("IdItem")!.GetValue(entidad)!,
            Nombre = (string)entidad.GetType().GetProperty("Nombre")!.GetValue(entidad)!,
            Precio = (decimal)entidad.GetType().GetProperty("Precio")!.GetValue(entidad)!,
            Disponible = (bool)entidad.GetType().GetProperty("Disponible")!.GetValue(entidad)!,
            Tipo = (string)entidad.GetType().GetProperty("Tipo")!.GetValue(entidad)!
        };
    }

public bool ExisteCadena(int idCadena)
    {
        return _catalogoRepositorio.ExisteCadena(idCadena);
    }
}
