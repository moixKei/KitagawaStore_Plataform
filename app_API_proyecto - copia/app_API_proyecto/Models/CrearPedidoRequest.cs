using System.ComponentModel.DataAnnotations;

namespace app_API_proyecto.Models
{
    public class CrearPedidoRequest
    {
        [Required]
        public int IdCliente { get; set; }
    }
}
