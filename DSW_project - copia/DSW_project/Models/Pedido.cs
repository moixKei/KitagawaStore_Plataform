 namespace DSW_project.Models
{
    public class Pedido
    {
        public int IdPedido { get; set; }
        public int IdCliente { get; set; }
        public string NombreCliente { get; set; } = string.Empty;
        public DateTime FechaPedido { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; } = string.Empty;
        public string DireccionEntrega { get; set; } = string.Empty;
        public string TelefonoContacto { get; set; } = string.Empty;
        public List<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();
    }
}
