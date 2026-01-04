namespace app_API_proyecto.Models
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string Correo { get; set; }
        public string Rol { get; set; }
        public DateTime FechaRegistro { get; set; }
        public bool Activo { get; set; }
        public DateTime? UltimoLogin { get; set; }

        // Datos cliente
        public string? Direccion { get; set; }
        public string? Telefono { get; set; }
    }
}
