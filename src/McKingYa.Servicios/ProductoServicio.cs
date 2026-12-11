using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Modelos;
using McKingYa.Servicios.Interfaces;

namespace McKingYa.Servicios;

public class ProductoServicio : IProductoServicio
{
    private readonly IProductoRepositorio _productoRepositorio;

    public ProductoServicio(IProductoRepositorio productoRepositorio)
    {
        _productoRepositorio = productoRepositorio;
    }

    public int Crear(Producto producto)
    {
        if (string.IsNullOrWhiteSpace(producto.Nombre))
            throw new ArgumentException("El nombre del producto no puede estar vacío");
        if (producto.Precio <= 0)
            throw new ArgumentException("El precio debe ser mayor a cero");

        return _productoRepositorio.Crear(producto);
    }

    public bool Editar(int idProducto, string nombre, decimal precio, bool disponible)
{
    if (string.IsNullOrWhiteSpace(nombre))
        throw new ArgumentException("El nombre del producto no puede estar vacío");
    if (precio <= 0)
        throw new ArgumentException("El precio debe ser mayor a cero");

    return _productoRepositorio.Editar(idProducto, nombre, precio, disponible);
}

}
