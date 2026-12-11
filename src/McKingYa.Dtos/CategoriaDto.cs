namespace McKingYa.Api.Dtos;

public class CategoriaDto
{
    public int IdCategoria { get; set; }
    public int IdCadena { get; set; }
    public string Nombre { get; set; } = string.Empty;
}

public class CategoriaCrearDto
{
    public int IdCadena { get; set; }
    public string Nombre { get; set; } = string.Empty;
}

public class CategoriaEditarDto
{
    public string Nombre { get; set; } = string.Empty;
}
