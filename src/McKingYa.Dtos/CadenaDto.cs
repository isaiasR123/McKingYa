namespace McKingYa.Api.Dtos;

// ✅ Para DEVOLVER datos (lectura)
public class CadenaDto
{
    public int IdCadena { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; }
}

// ✅ Para RECIBIR al CREAR
public class CadenaCrearDto
{
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; }
}

// ✅ Para RECIBIR al EDITAR
public class CadenaEditarDto
{
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; }
}
