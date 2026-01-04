using System.ComponentModel.DataAnnotations;

namespace DSW_project.Models
{
    public class CrearPedidoRequest
    {
        [Required(ErrorMessage = "El ID del cliente es requerido")]
        public int IdCliente { get; set; }

        // Información para mostrar en la vista
        public string NombreCliente { get; set; } = string.Empty;
        public string DireccionEntrega { get; set; } = string.Empty;
        public string TelefonoContacto { get; set; } = string.Empty;
        public string CorreoElectronico { get; set; } = string.Empty;

        // Datos del carrito para confirmación
        public List<DetallePedido> Items { get; set; } = new List<DetallePedido>();
        public decimal Total => Items.Sum(item => item.Subtotal);

        // Métodos de pago y envío
        public string MetodoPago { get; set; } = "Tarjeta";
        public string MetodoEnvio { get; set; } = "Estándar";

        [Required(ErrorMessage = "Debe aceptar los términos y condiciones")]
        [Display(Name = "Acepto términos y condiciones")]
        public bool AceptaTerminos { get; set; }
    }
}
