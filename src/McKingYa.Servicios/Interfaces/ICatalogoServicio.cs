using McKingYa.Api.Dtos;

namespace McKingYa.Servicios.Interfaces;

public interface ICatalogoServicio
{
    List<CatalogoItemDto> ObtenerPorCadena(int idCadena, bool soloDisponibles = true);
    CatalogoItemDto? BuscarItem(int idCadena, string textoBusqueda);
    bool ExisteCadena(int idCadena);
}
