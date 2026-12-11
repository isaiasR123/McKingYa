using McKingYa.Api.Dtos;

namespace McKingYa.Servicios.Interfaces;

public interface ICategoriaServicio
{
    int Crear(CategoriaCrearDto dto);
    bool Editar(int idCategoria, CategoriaEditarDto dto);
}
