namespace DSW_project.Models
{
    public class DetallePedido
    {
        public int IdProducto { get; set; }
        public string ProductoNombre { get; set; } = string.Empty;
        public string ImagenUrl { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal => Cantidad * PrecioUnitario;
        public string Categoria { get; set; } = string.Empty;
    }
}
