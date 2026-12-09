using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Interfaces;

public interface ICategoriaRepositorio
{
    Task<int> CrearAsync(Categoria categoria);
}
