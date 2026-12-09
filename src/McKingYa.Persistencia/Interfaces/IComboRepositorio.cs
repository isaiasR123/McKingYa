using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Interfaces;

public interface IComboRepositorio
{
    Task<int> CrearAsync(Combo combo);
    Task<bool> EditarAsync(int id, Combo combo);
}
