using app_API_proyecto.Models;
using app_API_proyecto.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace app_API_proyecto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly IPedido _pedidoRepository;

        public PedidosController(IPedido pedidoRepository)
        {
            _pedidoRepository = pedidoRepository;
        }

        private int? GetUserId()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId)) return null;
            return int.Parse(userId);
        }

        private string GetUserRole()
        {
            return HttpContext.Session.GetString("UserRole") ?? "";
        }

        // POST: api/pedidos/crear-desde-carrito
        [HttpPost("crear-desde-carrito")]
        public async Task<IActionResult> CrearPedidoDesdeCarrito()
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized(new { message = "Debe iniciar sesión" });

            if (GetUserRole() != "cliente")
                return Forbid();

            try
            {
                var pedidoId = await _pedidoRepository.CrearPedidoDesdeCarrito(userId.Value);
                return Ok(new
                {
                    message = "Pedido creado exitosamente",
                    idPedido = pedidoId
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/pedidos/mis-pedidos
        [HttpGet("mis-pedidos")]
        public async Task<IActionResult> GetMisPedidos()
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized(new { message = "Debe iniciar sesión" });

            if (GetUserRole() != "cliente")
                return Forbid();

            try
            {
                var pedidos = await _pedidoRepository.ObtenerPedidosPorCliente(userId.Value);
                return Ok(pedidos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener pedidos", error = ex.Message });
            }
        }

        // GET: api/pedidos/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPedido(int id)
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized(new { message = "Debe iniciar sesión" });

            try
            {
                var pedido = await _pedidoRepository.ObtenerPedidoPorId(id);

                if (pedido == null)
                    return NotFound(new { message = "Pedido no encontrado" });

                // Solo el cliente dueño o un admin puede ver el pedido
                var userRole = GetUserRole();
                if (userRole != "administrador" && pedido.IdCliente != userId.Value)
                    return Forbid();

                return Ok(pedido);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener pedido", error = ex.Message });
            }
        }

        // GET: api/pedidos
        [HttpGet]
        public async Task<IActionResult> GetAllPedidos()
        {
            var userRole = GetUserRole();
            if (userRole != "administrador")
                return Forbid();

            try
            {
                // Necesitarías implementar este método en el repository
                var pedidos = await _pedidoRepository.ObtenerTodosLosPedidos();
                return Ok(pedidos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener pedidos", error = ex.Message });
            }
        }

        // PUT: api/pedidos/{id}/estado
        [HttpPut("{id}/estado")]
        public async Task<IActionResult> ActualizarEstado(int id, [FromBody] string estado)
        {
            var userRole = GetUserRole();
            if (userRole != "administrador")
                return Forbid();

            try
            {
                // Necesitarías implementar este método en el repository
                var result = await _pedidoRepository.ActualizarEstadoPedido(id, estado);

                if (result)
                    return Ok(new { message = "Estado actualizado correctamente" });
                else
                    return BadRequest(new { message = "Error al actualizar estado" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }

        // DELETE: api/pedidos/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarPedido(int id)
        {
            var userRole = GetUserRole();
            if (userRole != "administrador")
                return Forbid();

            try
            {
                // Necesitarías implementar este método en el repository
                var result = await _pedidoRepository.EliminarPedido(id);

                if (result)
                    return Ok(new { message = "Pedido eliminado correctamente" });
                else
                    return BadRequest(new { message = "Error al eliminar pedido" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }
    }
}