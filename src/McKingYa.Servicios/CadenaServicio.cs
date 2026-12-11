using McKingYa.Api.Dtos;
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

public List<CadenaDto> ListarActivas()
    {
        var entidades = _cadenaRepositorio.ListarActivas();
        return entidades.Select(e => new CadenaDto
        {
            IdCadena = e.IdCadena,
            Nombre = e.Nombre,
            Activo = e.Activo
        }).ToList();
    }

public List<CadenaDto> ListarTodas()
    {
        var entidades = _cadenaRepositorio.ListarTodas();
        return entidades.Select(e => new CadenaDto
        {
            IdCadena = e.IdCadena,
            Nombre = e.Nombre,
            Activo = e.Activo
        }).ToList();
    }

public CadenaDto? ObtenerPorId(int idCadena)
    {
        var entidad = _cadenaRepositorio.ObtenerPorId(idCadena);
        if (entidad == null) return null;
        
        return new CadenaDto
        {
            IdCadena = entidad.IdCadena,
            Nombre = entidad.Nombre,
            Activo = entidad.Activo
        };
    }

public int Crear(CadenaCrearDto dto)
{
    if (string.IsNullOrWhiteSpace(dto.Nombre))
        throw new ArgumentException("El nombre de la cadena no puede estar vacío");

    var entidad = new Cadena
    {
        Nombre = dto.Nombre,
        Activo = dto.Activo
    };

    return _cadenaRepositorio.Crear(entidad);
}

public bool Editar(int idCadena, CadenaEditarDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nombre))
            throw new ArgumentException("El nombre no puede estar vacío");

        return _cadenaRepositorio.Editar(idCadena, dto.Nombre, dto.Activo);
    }
}
