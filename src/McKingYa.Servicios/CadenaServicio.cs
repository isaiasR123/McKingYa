using McKingYa.Persistencia.Interfaces;
using McKingYa.Persistencia.Modelos;
using McKingYa.Servicios.Interfaces;

namespace McKingYa.Servicios;

public class CadenaServicio : ICadenaServicio
{
    private readonly ICadenaRepositorio _cadenaRepositorio;

    public CadenaServicio(ICadenaRepositorio cadenaRepositorio)
    {
        _cadenaRepositorio = cadenaRepositorio;
    }

    public List<Cadena> ListarActivas()
    {
        return _cadenaRepositorio.ListarActivas();
    }

    public List<Cadena> ListarTodas()
    {
        return _cadenaRepositorio.ListarTodas();
    }

    public Cadena? ObtenerPorId(int idCadena)
    {
        return _cadenaRepositorio.ObtenerPorId(idCadena);
    }

    // ✅ Crear y Editar los dejamos para más adelante
    
    public int Crear(Cadena cadena)
{
    if (string.IsNullOrWhiteSpace(cadena.Nombre))
        throw new ArgumentException("El nombre de la cadena no puede estar vacío");

    return _cadenaRepositorio.Crear(cadena);
}


    public bool Editar(int idCadena, string nombre, bool activo)
    {
       if (string.IsNullOrWhiteSpace(nombre))
        throw new ArgumentException("El nombre no puede estar vacío");

    return _cadenaRepositorio.Editar(idCadena, nombre, activo);
    }
}
