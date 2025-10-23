namespace InventarioApp.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty; // ← agregado para quitar el warning
        public decimal Precio { get; set; }
        public int Cantidad { get; set; }
    }
}
