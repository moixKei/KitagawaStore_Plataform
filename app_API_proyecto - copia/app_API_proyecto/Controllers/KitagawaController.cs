using app_API_proyecto.Models;
using app_API_proyecto.Repository.DAO;
using Microsoft.AspNetCore.Mvc;

namespace app_API_proyecto.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KitagawaController : ControllerBase
    {
        [HttpGet("productos")]
        public async Task<ActionResult<List<Producto>>> GetProductos()
        {
            var lista = await Task.Run(() => new ProductoDAO().GetProductos());
            return Ok(lista);
        }

        [HttpGet("categorias")]
        public async Task<ActionResult<List<Categoria>>> GetCategorias()
        {
            var lista = await Task.Run(() => new CategoriaDAO().GetCategorias());
            return Ok(lista);
        }

        [HttpGet("paises")]
        public async Task<ActionResult<List<Pais>>> GetPaises()
        {
            var lista = await Task.Run(() => new PaisDAO().GetPaises());
            return Ok(lista);
        }

        [HttpGet("productos/{id}")]
        public async Task<ActionResult<Producto>> GetProducto(int id)
        {
            var producto = await Task.Run(() => new ProductoDAO().GetProducto(id));
            if (producto == null)
                return NotFound($"No se encontró el producto con ID {id}");

            return Ok(producto);
        }

        [HttpPost("productos")]
        public async Task<ActionResult<string>> InsertProducto([FromBody] Producto reg)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            string mensaje = await Task.Run(() => new ProductoDAO().CreateProducto(reg));
            return Ok(mensaje);
        }

        [HttpPut("productos")]
        public async Task<ActionResult<string>> UpdateProducto([FromBody] Producto reg)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            string mensaje = await Task.Run(() => new ProductoDAO().UpdateProducto(reg));
            return Ok(mensaje);
        }
        [HttpGet("productos/categoria/{idCategoria}")]
        public async Task<ActionResult<List<Producto>>> GetProductosPorCategoria(int idCategoria)
        {
            var productos = await Task.Run(() => new ProductoDAO().GetProductosPorCategoria(idCategoria));

            if (productos == null || !productos.Any())
            {
                return NotFound($"No se encontraron productos para la categoría con ID {idCategoria}");
            }

            return Ok(productos);
        }

        [HttpDelete("productos/{id}")]
        public async Task<ActionResult<string>> DeleteProducto(int id)
        {
            if (id <= 0)
                return BadRequest("ID de producto no válido");

            try
            {
                string mensaje = await Task.Run(() => new ProductoDAO().DeleteProducto(id));

                // Verificar si el mensaje indica éxito o error
                if (mensaje.Contains("Error") || mensaje.Contains("no existe") || mensaje.Contains("No se puede"))
                {
                    return BadRequest(mensaje);
                }

                return Ok(mensaje);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno del servidor: {ex.Message}");
            }
        }
    }
}
