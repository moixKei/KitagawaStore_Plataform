using System.ComponentModel.DataAnnotations;

namespace app_API_proyecto.Models
{
    public class AgregarAlCarritoRequest
    {
        [Required]
        public int IdProducto { get; set; }

        [Required]
        [Range(1, 100, ErrorMessage = "La cantidad debe ser entre 1 y 100")]
        public int Cantidad { get; set; }
    }
}
