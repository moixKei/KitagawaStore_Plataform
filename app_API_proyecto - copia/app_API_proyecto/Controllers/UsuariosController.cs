using app_API_proyecto.Models;
using app_API_proyecto.Repository.DAO;
using app_API_proyecto.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace app_API_proyecto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private UsuarioDAO _usuarioDao = new UsuarioDAO();

        [HttpPost("register")]
        public async Task<IActionResult> Registrar([FromBody] RegistroRequest request)
        {
            string mensaje = await Task.Run(() => _usuarioDao.RegistrarUsuario(request));
            return Ok(new { mensaje });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var usuario = await Task.Run(() => _usuarioDao.LoginUsuario(request.Correo, request.Contraseña));
            if (usuario == null)
                return Unauthorized(new { mensaje = "Credenciales inválidas" });

            return Ok(usuario);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var usuario = await Task.Run(() => _usuarioDao.ObtenerUsuarioPorId(id));
            if (usuario == null)
                return NotFound(new { mensaje = $"Usuario {id} no encontrado" });

            return Ok(usuario);
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var lista = await Task.Run(() => _usuarioDao.ListarUsuarios());
            return Ok(lista);
        }

        [HttpPut("cambiar-password/{id}")]
        public async Task<IActionResult> CambiarPassword(int id, [FromBody] dynamic body)
        {
            string actual = body.ContraseñaActual;
            string nueva = body.NuevaContraseña;

            string mensaje = await Task.Run(() => _usuarioDao.CambiarContraseña(id, actual, nueva));
            return Ok(new { mensaje });
        }
    }
}
