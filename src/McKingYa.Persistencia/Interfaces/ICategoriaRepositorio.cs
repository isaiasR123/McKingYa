using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Interfaces;

public interface ICategoriaRepositorio
{
    int Crear(Categoria categoria);
    bool Editar(int idCategoria, string nombre);
}
