using app_API_proyecto.Models;
using app_API_proyecto.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace app_API_proyecto.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CarritoController : ControllerBase
    {
        private readonly ICarrito _carritoRepository;

        public CarritoController(ICarrito carritoRepository)
        {
            _carritoRepository = carritoRepository;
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

        // GET: api/carrito
        [HttpGet]
        public async Task<IActionResult> GetCarrito()
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized(new { message = "Debe iniciar sesión" });

            if (GetUserRole() != "cliente")
                return Forbid();

            try
            {
                var carrito = await _carritoRepository.ObtenerCarrito(userId.Value);
                return Ok(carrito);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al obtener carrito", error = ex.Message });
            }
        }

        // POST: api/carrito
        [HttpPost]
        public async Task<IActionResult> AgregarAlCarrito([FromBody] AgregarAlCarritoRequest request)
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized(new { message = "Debe iniciar sesión" });

            if (GetUserRole() != "cliente")
                return Forbid();

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var result = await _carritoRepository.AgregarAlCarrito(userId.Value, request.IdProducto, request.Cantidad);

                if (result)
                    return Ok(new { message = "Producto agregado al carrito" });
                else
                    return BadRequest(new { message = "Error al agregar producto al carrito" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }

        // DELETE: api/carrito/{idProducto}
        [HttpDelete("{idProducto}")]
        public async Task<IActionResult> EliminarDelCarrito(int idProducto)
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized(new { message = "Debe iniciar sesión" });

            if (GetUserRole() != "cliente")
                return Forbid();

            try
            {
                var result = await _carritoRepository.EliminarDelCarrito(userId.Value, idProducto);

                if (result)
                    return Ok(new { message = "Producto eliminado del carrito" });
                else
                    return NotFound(new { message = "Producto no encontrado en el carrito" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }

        // DELETE: api/carrito
        [HttpDelete]
        public async Task<IActionResult> VaciarCarrito()
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized(new { message = "Debe iniciar sesión" });

            if (GetUserRole() != "cliente")
                return Forbid();

            try
            {
                await _carritoRepository.VaciarCarrito(userId.Value);
                return Ok(new { message = "Carrito vaciado correctamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al vaciar carrito", error = ex.Message });
            }
        }

        // PUT: api/carrito/{idProducto}/cantidad
        [HttpPut("{idProducto}/cantidad")]
        public async Task<IActionResult> ActualizarCantidad(int idProducto, [FromBody] int nuevaCantidad)
        {
            var userId = GetUserId();
            if (userId == null)
                return Unauthorized(new { message = "Debe iniciar sesión" });

            if (GetUserRole() != "cliente")
                return Forbid();

            if (nuevaCantidad <= 0)
                return BadRequest(new { message = "La cantidad debe ser mayor a 0" });

            try
            {
                // Primero eliminamos el producto
                await _carritoRepository.EliminarDelCarrito(userId.Value, idProducto);

                // Luego lo agregamos con la nueva cantidad
                var result = await _carritoRepository.AgregarAlCarrito(userId.Value, idProducto, nuevaCantidad);

                if (result)
                    return Ok(new { message = "Cantidad actualizada" });
                else
                    return BadRequest(new { message = "Error al actualizar cantidad" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
            }
        }
    }
}