namespace WebApiArticulosStock.DTOs;

public class LoteDto
{
    public int Id { get; set; }
    public string NumeroLote { get; set; } = "";
    public int CantidadStock { get; set; }
    public int CantidadInicial { get; set; }
    public decimal PrecioVenta { get; set; }
    public DateTime FechaIngreso { get; set; }
}