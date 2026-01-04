namespace app_API_proyecto.Models
{
    public class RegistroRequest
    {
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Contraseña { get; set; }
        public string Rol { get; set; } = "cliente";
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
    }
}
