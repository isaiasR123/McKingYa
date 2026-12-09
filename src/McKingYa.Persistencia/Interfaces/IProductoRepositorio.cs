using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Interfaces;

public interface IProductoRepositorio
{
    Task<int> CrearAsync(Producto producto);
    Task<bool> EditarAsync(int id, Producto producto);
}
