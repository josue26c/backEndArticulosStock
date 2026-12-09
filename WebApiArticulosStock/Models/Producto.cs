namespace WebApiArticulosStock.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Descripcion { get; set; } = "";
        public string Categoria { get; set; } = "";
        public List<Lote> Lotes { get; set; } = new();
    }
}
