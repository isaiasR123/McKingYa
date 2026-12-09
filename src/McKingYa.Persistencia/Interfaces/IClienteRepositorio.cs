namespace McKingYa.Persistencia.Interfaces;

public interface IClienteRepositorio
{
    Task<bool> ExisteAsync(int idCliente);
}
