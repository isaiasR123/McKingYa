using McKingYa.Persistencia.Modelos;

namespace McKingYa.Persistencia.Interfaces;

public interface ICadenaRepositorio
{
    Task<List<Cadena>> ListarActivasAsync();
    Task<List<Cadena>> ListarTodasAsync();
    Task<Cadena?> ObtenerPorIdAsync(int idCadena);
    Task<int> CrearAsync(Cadena cadena);
    Task<bool> EditarAsync(int idCadena, string nuevoNombre, bool nuevaActivo);
}
