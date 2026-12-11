namespace McKingYa.Api.Dtos;

public class ProductoDto
{
    public int IdProducto { get; set; }
    public int IdCadena { get; set; }
    public int IdCategoria { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public bool Disponible { get; set; }
}

public class ProductoCrearDto
{
    public int IdCadena { get; set; }
    public int IdCategoria { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public bool Disponible { get; set; }
}

public class ProductoEditarDto
{
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public bool Disponible { get; set; }
}
