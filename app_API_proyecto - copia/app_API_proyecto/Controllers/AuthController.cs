using app_API_proyecto.Models;
using app_API_proyecto.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace app_API_proyecto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUsuario _usuarioRepository;

        public AuthController(IUsuario usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var usuario = _usuarioRepository.LoginUsuario(request.Correo, request.Contraseña);

                if (usuario == null)
                    return Unauthorized(new { message = "Credenciales inválidas" });

                // Guardar en sesión
                HttpContext.Session.SetString("UserId", usuario.IdUsuario.ToString());
                HttpContext.Session.SetString("UserRole", usuario.Rol);
                HttpContext.Session.SetString("UserName", usuario.Nombre);

                return Ok(new
                {
                    message = "Login exitoso",
                    usuario = new
                    {
                        usuario.IdUsuario,
                        usuario.Nombre,
                        usuario.Correo,
                        usuario.Rol,
                        usuario.Direccion,
                        usuario.Telefono
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error en el login", error = ex.Message });
            }
        }

        // POST: api/auth/logout
        [HttpPost("logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return Ok(new { message = "Sesión cerrada correctamente" });
        }

        // GET: api/auth/perfil
        [HttpGet("perfil")]
        public IActionResult GetPerfil()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");
            var userName = HttpContext.Session.GetString("UserName");

            if (string.IsNullOrEmpty(userId))
                return Unauthorized(new { message = "No autenticado" });

            return Ok(new
            {
                IdUsuario = int.Parse(userId),
                Nombre = userName,
                Rol = userRole
            });
        }
    }
}