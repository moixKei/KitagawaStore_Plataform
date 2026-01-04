using DSW_project.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace DSW_project.Controllers
{
    public class PedidosController : Controller
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        static PedidosController()
        {
            _httpClient.BaseAddress = new Uri("https://localhost:7086/api/");
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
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

        // GET: Pedidos/Crear
        public async Task<IActionResult> Crear()
        {
            var userId = GetUserId();
            if (userId == null)
            {
                TempData["ErrorMessage"] = "Debe iniciar sesión para realizar un pedido";
                return RedirectToAction("Login", "Usuario");
            }

            try
            {
                // Obtener carrito del usuario
                var carritoResponse = await _httpClient.GetAsync($"Carrito/{userId}");
                if (!carritoResponse.IsSuccessStatusCode)
                {
                    TempData["ErrorMessage"] = "Error al cargar el carrito";
                    return RedirectToAction("Index", "Carrito");
                }

                var carritoJson = await carritoResponse.Content.ReadAsStringAsync();
                var carrito = JsonConvert.DeserializeObject<List<CarritoItem>>(carritoJson);

                if (carrito == null || !carrito.Any())
                {
                    TempData["ErrorMessage"] = "El carrito está vacío";
                    return RedirectToAction("Index", "Carrito");
                }

                // Obtener información del usuario
                var usuarioResponse = await _httpClient.GetAsync($"Usuarios/{userId}");
                if (!usuarioResponse.IsSuccessStatusCode)
                {
                    TempData["ErrorMessage"] = "Error al cargar información del usuario";
                    return RedirectToAction("Index", "Carrito");
                }

                var usuarioJson = await usuarioResponse.Content.ReadAsStringAsync();
                var usuario = JsonConvert.DeserializeObject<Usuario>(usuarioJson);

                var viewModel = new CrearPedidoRequest
                {
                    IdCliente = userId.Value,
                    NombreCliente = usuario?.Nombre ?? "",
                    DireccionEntrega = usuario?.Direccion ?? "",
                    TelefonoContacto = usuario?.Telefono ?? "",
                    CorreoElectronico = usuario?.Correo ?? "",
                    Items = carrito.Select(item => new DetallePedido
                    {
                        IdProducto = item.IdProducto,
                        ProductoNombre = item.ProductoNombre,
                        PrecioUnitario = item.PrecioUnitario,
                        Cantidad = item.Cantidad,
                        ImagenUrl = item.ImagenUrl
                    }).ToList()
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
                return RedirectToAction("Index", "Carrito");
            }
        }

        // POST: Pedidos/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(CrearPedidoRequest viewModel)
        {
            var userId = GetUserId();
            if (userId == null)
            {
                TempData["ErrorMessage"] = "Debe iniciar sesión para realizar un pedido";
                return RedirectToAction("Login", "Usuario");
            }

            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            try
            {
                var pedidoRequest = new
                {
                    IdCliente = userId.Value
                };

                var json = JsonConvert.SerializeObject(pedidoRequest);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("Pedidos/crear-desde-carrito", content);

                if (response.IsSuccessStatusCode)
                {
                    var pedidoId = await response.Content.ReadAsStringAsync();
                    TempData["SuccessMessage"] = "¡Pedido creado exitosamente!";
                    return RedirectToAction("Detalles", new { id = pedidoId });
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    ModelState.AddModelError("", error);
                    return View(viewModel);
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error: {ex.Message}");
                return View(viewModel);
            }
        }

        // GET: Pedidos/MisPedidos
        public async Task<IActionResult> MisPedidos()
        {
            var userId = GetUserId();
            if (userId == null)
            {
                TempData["ErrorMessage"] = "Debe iniciar sesión para ver sus pedidos";
                return RedirectToAction("Login", "Usuario");
            }

            try
            {
                var response = await _httpClient.GetAsync($"Pedidos/mis-pedidos/{userId}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var pedidos = JsonConvert.DeserializeObject<List<Pedido>>(json);
                    return View(pedidos);
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
            }

            return View(new List<Pedido>());
        }

        // GET: Pedidos/Detalles/5
        public async Task<IActionResult> Detalles(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"Pedidos/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var pedido = JsonConvert.DeserializeObject<Pedido>(json);

                    // Verificar que el usuario sea el dueño del pedido o admin
                    var userId = GetUserId();
                    var userRole = GetUserRole();

                    if (userRole != "administrador" && pedido?.IdCliente != userId)
                    {
                        TempData["ErrorMessage"] = "No tiene permisos para ver este pedido";
                        return RedirectToAction("MisPedidos");
                    }

                    return View(pedido);
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
            }

            TempData["ErrorMessage"] = "Pedido no encontrado";
            return RedirectToAction("MisPedidos");
        }

        // GET: Pedidos/Admin (solo administradores)
        public async Task<IActionResult> Admin()
        {
            var userRole = GetUserRole();
            if (userRole != "administrador")
            {
                TempData["ErrorMessage"] = "Acceso denegado";
                return RedirectToAction("Index", "Home");
            }

            try
            {
                var response = await _httpClient.GetAsync("Pedidos");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var pedidos = JsonConvert.DeserializeObject<List<Pedido>>(json);
                    return View(pedidos);
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error: {ex.Message}";
            }

            return View(new List<Pedido>());
        }

        // POST: Pedidos/ActualizarEstado/5
        [HttpPost]
        public async Task<IActionResult> ActualizarEstado(int id, string estado)
        {
            var userRole = GetUserRole();
            if (userRole != "administrador")
            {
                return Json(new { success = false, message = "Acceso denegado" });
            }

            try
            {
                var request = new { Estado = estado };
                var json = JsonConvert.SerializeObject(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"Pedidos/{id}/estado", content);

                if (response.IsSuccessStatusCode)
                {
                    return Json(new { success = true, message = "Estado actualizado" });
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return Json(new { success = false, message = error });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        // GET: Pedidos/Confirmacion
        public IActionResult Confirmacion()
        {
            return View();
        }
    }
}
