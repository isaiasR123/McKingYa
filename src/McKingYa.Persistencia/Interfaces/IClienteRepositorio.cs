using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Interfaces;

public interface IClienteRepositorio
{
    bool Existe(int idCliente);
    Cliente? ObtenerPorId(int idCliente);
}
