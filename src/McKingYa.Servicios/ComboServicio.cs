using McKingYa.Api.Dtos;
using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Modelos;
using McKingYa.Servicios.Interfaces;

namespace McKingYa.Servicios;

public class ComboServicio : IComboServicio
{
    private readonly IComboRepositorio _comboRepositorio;

    public ComboServicio(IComboRepositorio comboRepositorio)
    {
        _comboRepositorio = comboRepositorio;
    }

    public int Crear(ComboCrearDto dto)
    {
        var entidad = new Combo
        {
            IdCadena = dto.IdCadena,
            IdCategoria = dto.IdCategoria,
            Nombre = dto.Nombre,
            Precio = dto.Precio,
            Disponible = dto.Disponible
        };
        return _comboRepositorio.Crear(entidad);
    }

    public bool Editar(int idCombo, ComboEditarDto dto)
    {
        return _comboRepositorio.Editar(idCombo, dto.Nombre, dto.Precio, dto.Disponible);
    }
}
