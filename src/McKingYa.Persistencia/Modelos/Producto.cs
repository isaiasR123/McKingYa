namespace McKingYa.Persistencia.Modelos;

public class Producto
{
    public int Id { get; set; }
    public int IdCadena { get; set; }   // ✅ ESTA ES LA QUE FALTA
    public int IdCategoria { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public bool Disponible { get; set; }
}
