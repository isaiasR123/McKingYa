namespace McKingYa.Api.Dtos;

public class CatalogoItemDto
{
    public int IdItem { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public bool Disponible { get; set; }
    public string Tipo { get; set; } = string.Empty;
}
