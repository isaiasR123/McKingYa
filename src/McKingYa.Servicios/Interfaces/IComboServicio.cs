using McKingYa.Api.Dtos;

namespace McKingYa.Servicios.Interfaces;

public interface IComboServicio
{
    int Crear(ComboCrearDto dto);
    bool Editar(int idCombo, ComboEditarDto dto);
}
