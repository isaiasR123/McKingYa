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

    public int Crear(Categoria categoria)
    {
        if (string.IsNullOrWhiteSpace(categoria.Nombre))
            throw new ArgumentException("El nombre de la categoría no puede estar vacío");

        return _categoriaRepositorio.Crear(categoria);
    }

    public bool Editar(int idCategoria, string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre de la categoría no puede estar vacío");

        return _categoriaRepositorio.Editar(idCategoria, nombre);
    }
}
