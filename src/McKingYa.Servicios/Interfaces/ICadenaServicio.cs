using McKingYa.Api.Dtos;

namespace McKingYa.Servicios.Interfaces;

public interface ICadenaServicio
{
    List<CadenaDto> ListarActivas();
    List<CadenaDto> ListarTodas();
    CadenaDto? ObtenerPorId(int idCadena);
    int Crear(CadenaCrearDto cadena);
    bool Editar(int idCadena, CadenaEditarDto cadena);
}
