using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Interfaces;

public interface IClienteRepositorio
{
    Task<bool> ExisteAsync(int idCliente);
    Task<Cliente?> ObtenerPorIdAsync(int idCliente);
}
