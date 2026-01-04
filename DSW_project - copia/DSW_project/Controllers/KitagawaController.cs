using DSW_project.Models;
using Newtonsoft.Json;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http;

namespace DSW_project.Controllers
{
    public class KitagawaController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> ListaProductos()
        {
            List<Producto> productos = new();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7086/api/Kitagawa/");
                HttpResponseMessage response = await client.GetAsync("productos");

                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    productos = JsonConvert.DeserializeObject<List<Producto>>(apiResponse);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Error al obtener productos desde la API.");
                }
            }

            return View(productos);
        }
        public async Task<IActionResult> Create()
        {
            // Aquí deberías obtener las categorías y países de tu API o base de datos
            List<SelectListItem> categorias = new List<SelectListItem>();
            List<SelectListItem> paises = new List<SelectListItem>();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7086/api/Kitagawa/");

                // Obtener categorías
                var responseCategorias = await client.GetAsync("categorias");
                if (responseCategorias.IsSuccessStatusCode)
                {
                    var jsonCategorias = await responseCategorias.Content.ReadAsStringAsync();
                    var listaCategorias = JsonConvert.DeserializeObject<List<Categoria>>(jsonCategorias);

                    categorias = listaCategorias.Select(c => new SelectListItem
                    {
                        Value = c.IdCategoria.ToString(),
                        Text = c.NomCategoria
                    }).ToList();
                }

                // Obtener países
                var responsePaises = await client.GetAsync("paises");
                if (responsePaises.IsSuccessStatusCode)
                {
                    var jsonPaises = await responsePaises.Content.ReadAsStringAsync();
                    var listaPaises = JsonConvert.DeserializeObject<List<Pais>>(jsonPaises);

                    paises = listaPaises.Select(p => new SelectListItem
                    {
                        Value = p.IdPais.ToString(),
                        Text = p.NomPais
                    }).ToList();
                }
            }

            ViewBag.Categorias = categorias;
            ViewBag.Paises = paises;

            return View(new Producto());
        }

        [HttpPost]
        public async Task<IActionResult> Create(Producto reg)
        {
            string mensaje = "";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7086/api/Kitagawa/");
                StringContent content = new StringContent(JsonConvert.SerializeObject(reg), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync("productos", content);
                string apiResponse = await response.Content.ReadAsStringAsync();
                mensaje = apiResponse;
            }

            ViewBag.Mensaje = mensaje;
            await CreateSelectLists();

            return View(new Producto());
        }

        private async Task CreateSelectLists()
        {
            // Método auxiliar para cargar listas en ViewBag si quieres reutilizarlo
            // Implementa como en el método Create
        }

        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id)) return RedirectToAction("ListaProductos");

            Producto reg = new Producto();
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("https://localhost:7086/api/Kitagawa/");
                HttpResponseMessage response = await client.GetAsync("productos/" + id);

                if (response.IsSuccessStatusCode)
                {
                    string apiResponse = await response.Content.ReadAsStringAsync();
                    reg = JsonConvert.DeserializeObject<Producto>(apiResponse);
                }
                else
                {
                    ViewBag.mensaje = "Error al cargar el producto: " + response.StatusCode;
                    return RedirectToAction("ListaProductos");
                }
            }
            return View(reg);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Producto reg)
        {
            string mensaje = "";
            bool isSuccess = false;

            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("https://localhost:7086/");
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                    // Intenta con ambas posibles rutas del API
                    HttpResponseMessage response;

                    // Opción 1: Ruta como está en tu API
                    response = await client.PutAsJsonAsync("api/Kitagawa/productos", reg);

                    // Si falla, prueba la opción 2 (común en APIs REST)
                    if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        response = await client.PutAsJsonAsync($"api/Kitagawa/productos/{reg.IdProducto}", reg);
                    }

                    if (response.IsSuccessStatusCode)
                    {
                        string apiResponse = await response.Content.ReadAsStringAsync();
                        mensaje = apiResponse; // El mensaje que devuelve tu API
                        isSuccess = true;
                    }
                    else
                    {
                        mensaje = $"Error al actualizar el producto. Código: {response.StatusCode}";

                        // Lee el contenido del error si está disponible
                        if (response.Content != null)
                        {
                            string errorContent = await response.Content.ReadAsStringAsync();
                            if (!string.IsNullOrEmpty(errorContent))
                            {
                                mensaje += $". Detalles: {errorContent}";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                mensaje = $"Error de conexión: {ex.Message}";
            }

            ViewBag.mensaje = mensaje;
            ViewBag.isSuccess = isSuccess;

            // Si fue exitoso, redirige al listado
            if (isSuccess)
            {
                return RedirectToAction("ListaProductos");
            }

            // Si falló, muestra la vista otra vez con los errores
            return View(reg);
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return RedirectToAction("ListaProductos");

            try
            {
                Producto producto = new Producto();
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("https://localhost:7086/api/Kitagawa/");
                    HttpResponseMessage response = await client.GetAsync("productos/" + id);

                    if (response.IsSuccessStatusCode)
                    {
                        string apiResponse = await response.Content.ReadAsStringAsync();
                        producto = JsonConvert.DeserializeObject<Producto>(apiResponse);

                        if (producto == null)
                        {
                            ViewBag.mensaje = "Producto no encontrado";
                            return RedirectToAction("ListaProductos");
                        }
                    }
                    else
                    {
                        ViewBag.mensaje = "Error al cargar el producto: " + response.StatusCode;
                        return RedirectToAction("ListaProductos");
                    }
                }
                return View(producto);
            }
            catch (Exception ex)
            {
                ViewBag.mensaje = "Error: " + ex.Message;
                return RedirectToAction("ListaProductos");
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            string mensaje = "";
            bool isSuccess = false;

            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("https://localhost:7086/");
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

                    HttpResponseMessage response = await client.DeleteAsync($"api/Kitagawa/productos/{id}");

                    if (response.IsSuccessStatusCode)
                    {
                        // Leer el mensaje de éxito directamente como string
                        mensaje = await response.Content.ReadAsStringAsync();
                        isSuccess = true;
                    }
                    else
                    {
                        // Leer el mensaje de error directamente como string
                        mensaje = await response.Content.ReadAsStringAsync();

                        // Si está vacío, usar el código de estado
                        if (string.IsNullOrEmpty(mensaje))
                        {
                            mensaje = $"Error al eliminar el producto. Código: {response.StatusCode}";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                mensaje = $"Error de conexión: {ex.Message}";
            }

            if (isSuccess)
            {
                TempData["successMessage"] = mensaje;
                return RedirectToAction("ListaProductos");
            }
            else
            {
                TempData["errorMessage"] = mensaje;
                return RedirectToAction("Delete", new { id = id });
            }
        }
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
                return RedirectToAction("ListaProductos");

            Producto producto = null;
            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri("https://localhost:7086/api/Kitagawa/");
                    HttpResponseMessage response = await client.GetAsync("productos/" + id);

                    if (response.IsSuccessStatusCode)
                    {
                        string apiResponse = await response.Content.ReadAsStringAsync();
                        producto = JsonConvert.DeserializeObject<Producto>(apiResponse);

                        if (producto == null)
                        {
                            TempData["errorMessage"] = "Producto no encontrado.";
                            return RedirectToAction("ListaProductos");
                        }
                    }
                    else
                    {
                        TempData["errorMessage"] = "Error al obtener el producto.";
                        return RedirectToAction("ListaProductos");
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["errorMessage"] = "Error de conexión: " + ex.Message;
                return RedirectToAction("ListaProductos");
            }

            return View(producto);
        }

    }
}
