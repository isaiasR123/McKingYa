using McKingYa.Api.Dtos;

namespace McKingYa.Servicios.Interfaces;

public interface IProductoServicio
{
    int Crear(ProductoCrearDto dto);
    bool Editar(int idProducto, ProductoEditarDto dto);
}
