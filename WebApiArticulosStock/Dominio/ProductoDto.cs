namespace WebApiArticulosStock.DTOs;

public class ProductoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Categoria { get; set; } = "";
    public List<LoteDto> Lotes { get; set; } = new();
}