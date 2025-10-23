namespace InventarioApp.Models
{
    public class Insumo
    {
        public int IdInsumo { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal CantidadActual { get; set; }
        public decimal CantidadMinima { get; set; }
    }
}
