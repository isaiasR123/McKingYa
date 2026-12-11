using McKingYa.Persistencia.Modelos;

namespace McKingYa.Servicios.Interfaces;

public interface IProductoServicio
{
    int Crear(Producto producto);
    bool Editar(int idProducto, string nombre, decimal precio, bool disponible);
}
