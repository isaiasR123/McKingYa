using McKingYa.Persistencia.Modelos;


public interface IClienteRepositorio
{
    Task<bool> ExisteAsync(int idCliente);
}
