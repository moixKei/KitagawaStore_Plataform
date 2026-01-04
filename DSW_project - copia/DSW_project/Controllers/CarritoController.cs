using DSW_project.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace DSW_project.Controllers
{
    public class CarritoController : Controller
    {
        private readonly string _apiBaseUrl = "https://localhost:7086/api/";
        private static readonly HttpClient _httpClient = new HttpClient();

        static CarritoController()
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

        // GET: Carrito/Index
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            if (userId == null)
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return PartialView("_CarritoDropdown", new List<CarritoItem>());
                }
                return RedirectToAction("Login", "Usuario");
            }

            var carrito = new List<CarritoItem>();

            try
            {
                var response = await _httpClient.GetAsync($"Carrito/{userId}");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    carrito = JsonConvert.DeserializeObject<List<CarritoItem>>(json);
                }
            }
            catch { }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_CarritoDropdown", carrito);
            }

            return View(carrito);
        }


        // POST: Carrito/Agregar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Agregar(AgregarAlCarritoRequest request)
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { success = false, message = "Debe iniciar sesión" });
            }

            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Datos inválidos" });
            }

            try
            {
                using var client = new HttpClient();
                client.BaseAddress = new Uri($"{Request.Scheme}://{Request.Host}/"); // apunta a tu API local
                client.DefaultRequestHeaders.Add("Accept", "application/json");

                // Agregamos el token antiforgery si lo necesitas
                var token = HttpContext.Request.Form["__RequestVerificationToken"];
                if (!string.IsNullOrEmpty(token))
                {
                    //client.DefaultRequestHeaders.Add("RequestVerificationToken", token);
                }

                var json = JsonConvert.SerializeObject(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync("api/carrito", content);

                var responseContent = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    return Json(new { success = true, message = "Producto agregado al carrito" });
                }
                else
                {
                    return Json(new { success = false, message = responseContent });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }


        // POST: Carrito/ActualizarCantidad
        [HttpPost]
        public async Task<IActionResult> ActualizarCantidad(int idProducto, int cantidad)
        {
            var userId = GetUserId();
            if (userId == null)
            {
                return Json(new { success = false, message = "Debe iniciar sesión" });
            }

            try
            {
                var request = new
                {
                    IdCliente = userId.Value,
                    IdProducto = idProducto,
                    NuevaCantidad = cantidad
                };

                var json = JsonConvert.SerializeObject(request);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync("Carrito/actualizar-cantidad", content);

                if (response.IsSuccessStatusCode)
                {
                    return Json(new { success = true, message = "Cantidad actualizada" });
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

        // POST: Carrito/Eliminar
        [HttpPost]
        public async Task<IActionResult> Eliminar(int idProducto)
        {
            var userId = GetUserId();
            if (userId == null)
            {
                return Json(new { success = false, message = "Debe iniciar sesión" });
            }

            try
            {
                var response = await _httpClient.DeleteAsync($"Carrito/eliminar/{userId}/{idProducto}");

                if (response.IsSuccessStatusCode)
                {
                    return Json(new { success = true, message = "Producto eliminado del carrito" });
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

        // POST: Carrito/Vaciar
        [HttpPost]
        public async Task<IActionResult> Vaciar()
        {
            var userId = GetUserId();
            if (userId == null)
            {
                return Json(new { success = false, message = "Debe iniciar sesión" });
            }

            try
            {
                var response = await _httpClient.DeleteAsync($"Carrito/vaciar/{userId}");

                if (response.IsSuccessStatusCode)
                {
                    return Json(new { success = true, message = "Carrito vaciado" });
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

        // GET: Carrito/Contador
        public async Task<IActionResult> Contador()
        {
            var userId = GetUserId();
            if (userId == null)
            {
                return Json(new { count = 0 });
            }

            try
            {
                var response = await _httpClient.GetAsync($"Carrito/contador/{userId}");
                if (response.IsSuccessStatusCode)
                {
                    var count = await response.Content.ReadAsStringAsync();
                    return Json(new { count = int.Parse(count) });
                }
            }
            catch
            {
                // Silently fail
            }

            return Json(new { count = 0 });
        }

    }
}
