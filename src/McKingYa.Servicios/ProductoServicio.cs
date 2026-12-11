using McKingYa.Api.Dtos;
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

public int Crear(ProductoCrearDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            throw new ArgumentException("El nombre del producto no puede estar vacío");
        if (dto.Precio <= 0)
            throw new ArgumentException("El precio debe ser mayor a cero");

        var entidad = new Producto
        {
            IdCadena = dto.IdCadena,
            IdCategoria = dto.IdCategoria,
            Nombre = dto.Nombre,
            Precio = dto.Precio,
            Disponible = dto.Disponible
        };

        return _productoRepositorio.Crear(entidad);
    }

public bool Editar(int idProducto, ProductoEditarDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            throw new ArgumentException("El nombre del producto no puede estar vacío");
        if (dto.Precio <= 0)
            throw new ArgumentException("El precio debe ser mayor a cero");

        return _productoRepositorio.Editar(idProducto, dto.Nombre, dto.Precio, dto.Disponible);
    }
}
