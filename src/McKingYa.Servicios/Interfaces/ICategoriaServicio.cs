using McKingYa.Persistencia.Modelos;

namespace McKingYa.Servicios.Interfaces;

public interface ICategoriaServicio
{
    int Crear(Categoria categoria);
    bool Editar(int idCategoria, string nombre);
}
