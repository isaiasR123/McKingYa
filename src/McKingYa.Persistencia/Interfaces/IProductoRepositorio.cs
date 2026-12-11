using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Interfaces;

public interface IProductoRepositorio
{
    int Crear(Producto producto);
    bool Editar(int idProducto, string nombre, decimal precio, bool disponible);
}
