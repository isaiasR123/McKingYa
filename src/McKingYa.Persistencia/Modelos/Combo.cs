namespace McKingYa.Persistencia.Modelos;


public class Combo
{
    public int IdCombo { get; set; }
    public int IdCadena { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public string? ImagenUrl { get; set; }
    public bool Disponible { get; set; }
    public List<ComboComponente> Componentes { get; set; } = new();
}

public class ComboComponente
{
    public int IdProducto { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public int Cantidad { get; set; }
}
