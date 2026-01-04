using System.ComponentModel.DataAnnotations;

namespace DSW_project.Models
{
    public class CarritoItem
    {
        public int IdCarrito { get; set; }
        public int IdProducto { get; set; }
        public string ProductoNombre { get; set; } = string.Empty;
        public decimal PrecioUnitario { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal { get; set; }
        public string ImagenUrl { get; set; } = string.Empty;
        public DateTime FechaAgregado { get; set; }
    }
}
