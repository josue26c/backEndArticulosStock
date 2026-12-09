namespace WebApiArticulosStock.Models
{
    public class Lote
    {
        public int Id { get; set; }
        public string NumeroLote { get; set; } = ""; 
        public DateTime FechaIngreso { get; set; } = DateTime.Now;
        public DateTime? FechaVencimiento { get; set; }

        public decimal PrecioCompra { get; set; }
        public decimal PrecioVenta { get; set; }
        public int StockInicial { get; set; }
        public int StockActual { get; set; }

        // Relación
        public int ProductoId { get; set; }
        public Producto Producto { get; set; } = null!;
    }
}
