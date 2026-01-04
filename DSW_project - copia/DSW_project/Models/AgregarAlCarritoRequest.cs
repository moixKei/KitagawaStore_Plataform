using System.ComponentModel.DataAnnotations;

namespace DSW_project.Models
{
    public class AgregarAlCarritoRequest
    {
        [Required(ErrorMessage = "El ID del producto es requerido")]
        public int IdProducto { get; set; }

        [Required(ErrorMessage = "La cantidad es requerida")]

        public int Cantidad { get; set; } = 1;

        // Campos para mostrar en la vista
        public string ProductoNombre { get; set; } = string.Empty;
        public decimal PrecioUnitario { get; set; }
        public string ImagenUrl { get; set; } = string.Empty;
        public int StockDisponible { get; set; }
        public string Categoria { get; set; } = string.Empty;

        // Propiedad calculada
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}
