using McKingYa.Api.Dtos;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Modelos;
using McKingYa.Servicios.Interfaces;

namespace McKingYa.Servicios;

public class CategoriaServicio : ICategoriaServicio
{
private readonly ICategoriaRepositorio _categoriaRepositorio;

public CategoriaServicio(ICategoriaRepositorio categoriaRepositorio)
    {
        _categoriaRepositorio = categoriaRepositorio;
    }

public int Crear(CategoriaCrearDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            throw new ArgumentException("El nombre de la categoría no puede estar vacío");

        var entidad = new Categoria
        {
            IdCadena = dto.IdCadena,
            Nombre = dto.Nombre
        };

        return _categoriaRepositorio.Crear(entidad);
    }

public bool Editar(int idCategoria, CategoriaEditarDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            throw new ArgumentException("El nombre de la categoría no puede estar vacío");

        return _categoriaRepositorio.Editar(idCategoria, dto.Nombre);
    }
}
